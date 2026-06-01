namespace PlanetWar.Game;
//відповідає за логіку гри, створення планет, захоплення планет, визначення переможця
public class GameRoom
{
    public string Code { get; }
    public GameState State { get; } = new();

    public object SyncRoot { get; } = new();
    public bool LoopRunning { get; set; }
    public GameRoom(string code, string hostConnectionId, string hostName)
    {
        Code = code;

        State.Players.Add(new Player
        {
            Id = hostConnectionId,
            Name = hostName,
            Color = "#4f8cff"
        });
    }

    public bool AddPlayer(string connectionId, string name)//кольори для різних гравців, поки що лише 2 гравці
    {
        if (State.Started) return false;
        if (State.Players.Count >= 4) return false;

        var colors = new[] { "#ff4f4f", "#4fff7b", "#ffcc4f", "#b44fff" };

        State.Players.Add(new Player
        {
            Id = connectionId,
            Name = name,
            Color = colors[State.Players.Count - 1]
        });

        return true;
    }

    public void Start()
    {
        State.Started = true;
        State.WinnerId = null;
        GenerateMap();
    }

    private void GenerateMap()//створює ппланет
    {
        State.Planets.Clear();
        State.CaptureLinks.Clear();

        var p1 = State.Players[0];
        var p2 = State.Players[1];

        State.Planets.Add(new Planet
        {
            Id = 1,
            X = 120,
            Y = 250,
            Size = 40,
            IsMain = true,
            OwnerId = p1.Id,
            CapturePoints = 50,
            MaxCapturePoints = 50,
            CaptureSpeed = 1.0f
        });

        State.Planets.Add(new Planet
        {
            Id = 2,
            X = 680,
            Y = 250,
            Size = 40,
            IsMain = true,
            OwnerId = p2.Id,
            CapturePoints = 50,
            MaxCapturePoints = 50,
            CaptureSpeed = 1.0f
        });

        State.Planets.Add(new Planet
        {
            Id = 3,
            X = 400,
            Y = 120,
            Size = 25,
            CapturePoints = 25,
            MaxCapturePoints = 25,
            CaptureSpeed = 0.5f
        });

        State.Planets.Add(new Planet
        {
            Id = 4,
            X = 400,
            Y = 380,
            Size = 35,
            CapturePoints = 35,
            MaxCapturePoints = 35,
            CaptureSpeed = 1.5f
        });

        State.Planets.Add(new Planet
        {
            Id = 5,
            X = 250,
            Y = 180,
            Size = 20,
            CapturePoints = 15,
            MaxCapturePoints = 15,
            CaptureSpeed = 0.5f
        });

        State.Planets.Add(new Planet
        {
            Id = 6,
            X = 550,
            Y = 320,
            Size = 20,
            CapturePoints = 15,
            MaxCapturePoints = 15,
            CaptureSpeed = 0.5f
        });
    }

    public void StartCapture(string playerId, int fromId, int toId)
    {
        if (!State.Started || State.WinnerId != null) return;
        if (fromId == toId) return;

        var from = State.Planets.FirstOrDefault(p => p.Id == fromId);
        var to = State.Planets.FirstOrDefault(p => p.Id == toId);

        if (from == null || to == null) return;
        //Player can only use their own planet
        if (from.OwnerId != playerId) return;
        //Cannot capture your own planet
        if (to.OwnerId == playerId) return;
        //Дві початкові планети не можуть захоплювати одна одну
        if (from.IsMain && to.IsMain) return;

        //Одна планета не може захоплювати кілька інших одночасно. Неможливо A -> B і A -> C
        if (State.CaptureLinks.Any(l => l.FromPlanetId == fromId)) return;
        //Планети не можуть захоплювати одна одну одночасно. Неможливо A -> B і B -> A
        if (State.CaptureLinks.Any(l => l.FromPlanetId == toId && l.ToPlanetId == fromId)) return;

        //Одна планета не може бути захоплена кількома іншими одночасно. Неможливо A -> C і B -> C
        if (State.CaptureLinks.Any(l => l.ToPlanetId == toId)) return;

        State.CaptureLinks.Add(new CaptureLink
        {
            OwnerId = playerId,
            FromPlanetId = fromId,
            ToPlanetId = toId
        });
    }

    public void Update(float deltaTime)
    {
        if (!State.Started || State.WinnerId != null) return;

        UpdateCaptureLinks(deltaTime);
        CheckWinner();
    }

    private void UpdateCaptureLinks(float deltaTime)//міняє поведінку планет, які захоплюють інші планети
{
    for (int i = State.CaptureLinks.Count - 1; i >= 0; i--)
    {
        if (i >= State.CaptureLinks.Count)
        {
            continue;
        }

        var link = State.CaptureLinks[i];

        var from = State.Planets.FirstOrDefault(p => p.Id == link.FromPlanetId);
        var to = State.Planets.FirstOrDefault(p => p.Id == link.ToPlanetId);

        if (from == null || to == null)
        {
            State.CaptureLinks.RemoveAt(i);
            continue;
        }
        // If the source planet was captured, its outgoing capture stops
        if (from.OwnerId != link.OwnerId)
        {
            State.CaptureLinks.RemoveAt(i);
            continue;
        }

        // If target is already owned by same player, stop this link.
        if (to.OwnerId == link.OwnerId)
        {
            State.CaptureLinks.RemoveAt(i);
            continue;
        }

        link.TickProgress += deltaTime * from.CaptureSpeed;

        while (link.TickProgress >= 1f)
        {
            link.TickProgress -= 1f;
            link.PulseCounter++;

            to.CapturePoints -= 1f;

            if (to.CapturePoints <= 0)
            {
                CapturePlanet(link.OwnerId, to);

                break;
            }
        }
    }
}

    private void CapturePlanet(string newOwnerId, Planet capturedPlanet)//відповідає за зміну власника планети після її захоплення
{
    capturedPlanet.OwnerId = newOwnerId;
    capturedPlanet.CapturePoints = capturedPlanet.MaxCapturePoints;
    State.CaptureLinks.RemoveAll(link =>
        link.FromPlanetId == capturedPlanet.Id ||
        link.ToPlanetId == capturedPlanet.Id
    );
}

    private void CheckWinner()//перевіряє коли хтось виграв(0 планет у власності програвшого)
    {
        foreach (var player in State.Players)
        {
            player.Alive = State.Planets.Any(p => p.OwnerId == player.Id);
        }

        var alivePlayers = State.Players.Where(p => p.Alive).ToList();

        if (State.Started && alivePlayers.Count == 1)
        {
            State.WinnerId = alivePlayers[0].Id;
            State.CaptureLinks.Clear();
        }
    }
}