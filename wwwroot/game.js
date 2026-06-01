const connection = new signalR.HubConnectionBuilder()
    .withUrl("/gamehub")
    .build();

let gameCode = "";
let state = null;
let selectedPlanet = null;

const canvas = document.getElementById("canvas");
const ctx = canvas.getContext("2d");

connection.on("GameStarted", newState => {
    state = newState;

    document.getElementById("menu").classList.add("hidden");
    document.getElementById("game").classList.remove("hidden");
    document.getElementById("gameInfo").innerText = "Game Code: " + gameCode;
    console.log("Updated:", state.planets.map(p => ({
        id: p.id,
        owner: p.ownerId,
        points: p.capturePoints
    })));
    draw();
});

connection.on("StateUpdated", newState => {
    state = newState;
    draw();
});

async function startConnection() {
    if (connection.state === "Disconnected") {
        await connection.start();
    }
}

async function hostGame() {
    await startConnection();

    const name = document.getElementById("nameInput").value.trim();

    if (!name) {
        alert("Enter your name.");
        return;
    }

    gameCode = await connection.invoke("HostGame", name);

    document.getElementById("status").innerText =
        "Waiting for another player. Game code: " + gameCode;
}

async function joinGame() {
    await startConnection();

    const name = document.getElementById("nameInput").value.trim();
    const code = document.getElementById("codeInput").value.trim();

    if (!name || !code) {
        alert("Enter your name and game code.");
        return;
    }

    gameCode = code;

    const success = await connection.invoke("JoinGame", code, name);

    if (!success) {
        alert("Could not join game.");
    }
}

canvas.addEventListener("click", async event => {
    if (!state || state.winnerId) return;

    const rect = canvas.getBoundingClientRect();
    const x = event.clientX - rect.left;
    const y = event.clientY - rect.top;

    const planet = getPlanetAt(x, y);
    if (!planet) return;

    if (!selectedPlanet) {
        selectedPlanet = planet;
        draw();
        return;
    }

    await connection.invoke(
        "StartCapture",
        gameCode,
        selectedPlanet.id,
        planet.id
    );

    selectedPlanet = null;
    draw();
});

function getPlanetAt(x, y) {
    for (const planet of state.planets) {
        const dx = x - planet.x;
        const dy = y - planet.y;
        const distance = Math.sqrt(dx * dx + dy * dy);

        if (distance <= planet.size) {
            return planet;
        }
    }

    return null;
}

function draw() {
    if (!state) return;

    ctx.clearRect(0, 0, canvas.width, canvas.height);

    drawCaptureLinks();
    drawPlanets();
    drawWinner();
}

function drawCaptureLinks() {
    for (const link of state.captureLinks) {
        const from = state.planets.find(p => p.id === link.fromPlanetId);
        const to = state.planets.find(p => p.id === link.toPlanetId);
        const owner = state.players.find(p => p.id === link.ownerId);

        if (!from || !to || !owner) continue;

        const progress = link.tickProgress ?? 0;

        const pulseWidth = 3 + Math.sin(progress * Math.PI * 2) * 2;

        ctx.beginPath();
        ctx.moveTo(from.x, from.y);
        ctx.lineTo(to.x, to.y);
        ctx.strokeStyle = owner.color;
        ctx.lineWidth = Math.max(2, pulseWidth);
        ctx.stroke();

        const pulseX = from.x + (to.x - from.x) * progress;
        const pulseY = from.y + (to.y - from.y) * progress;

        ctx.beginPath();
        ctx.arc(pulseX, pulseY, 6, 0, Math.PI * 2);
        ctx.fillStyle = owner.color;
        ctx.fill();

        drawArrow(from.x, from.y, to.x, to.y, owner.color);
    }
}

function drawArrow(x1, y1, x2, y2, color) {
    const angle = Math.atan2(y2 - y1, x2 - x1);
    const arrowSize = 12;

    const targetOffset = 30;
    const arrowX = x2 - Math.cos(angle) * targetOffset;
    const arrowY = y2 - Math.sin(angle) * targetOffset;

    ctx.beginPath();
    ctx.moveTo(arrowX, arrowY);
    ctx.lineTo(
        arrowX - arrowSize * Math.cos(angle - Math.PI / 6),
        arrowY - arrowSize * Math.sin(angle - Math.PI / 6)
    );
    ctx.lineTo(
        arrowX - arrowSize * Math.cos(angle + Math.PI / 6),
        arrowY - arrowSize * Math.sin(angle + Math.PI / 6)
    );
    ctx.closePath();

    ctx.fillStyle = color;
    ctx.fill();
}

function drawPlanets() {
    for (const planet of state.planets) {
        const owner = state.players.find(p => p.id === planet.ownerId);

        ctx.beginPath();
        ctx.arc(planet.x, planet.y, planet.size, 0, Math.PI * 2);
        ctx.fillStyle = owner ? owner.color : "#666";
        ctx.fill();

        ctx.strokeStyle =
            selectedPlanet && selectedPlanet.id === planet.id
                ? "yellow"
                : "white";

        ctx.lineWidth = 3;
        ctx.stroke();

        ctx.textAlign = "center";
        ctx.fillStyle = "white";

        if (!owner) {
    ctx.font = "bold 14px Arial";
    ctx.fillText(
        `${Math.ceil(planet.capturePoints)}`,
        planet.x,
        planet.y + 5
    );
} else {
    ctx.font = "bold 12px Arial";
    ctx.fillText(owner.name, planet.x, planet.y - 10);

    ctx.font = "11px Arial";
    ctx.fillText(
        `DEF: ${Math.ceil(planet.capturePoints)}`,
        planet.x,
        planet.y + 5
    );

    ctx.fillText(
        `SPD: ${planet.captureSpeed}/s`,
        planet.x,
        planet.y + 19
    );
}
    }
}

function drawWinner() {
    if (!state.winnerId) return;

    const winner = state.players.find(p => p.id === state.winnerId);

    ctx.fillStyle = "white";
    ctx.font = "32px Arial";
    ctx.textAlign = "center";
    ctx.fillText(
        `${winner.name} wins! Reload the page to play again.`,
        canvas.width / 2,
        canvas.height / 2
    );
}