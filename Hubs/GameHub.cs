using Microsoft.AspNetCore.SignalR;

namespace PlanetWar.Hubs;

public class GameHub : Hub//відповідає за обробку запитів від клієнтів, таких як створення кімнати, приєднання до кімнати та початок захоплення планети
{
    private readonly GameManager _gameManager;

    public GameHub(GameManager gameManager)
    {
        _gameManager = gameManager;
    }

    public async Task<string> HostGame(string playerName)
    {
        var code = _gameManager.CreateRoom(Context.ConnectionId, playerName);

        await Groups.AddToGroupAsync(Context.ConnectionId, code);

        return code;
    }

    public async Task<bool> JoinGame(string code, string playerName)
    {
        var room = _gameManager.GetRoom(code);
        if (room == null) return false;

        bool added;

        lock (room.SyncRoot)
        {
            added = room.AddPlayer(Context.ConnectionId, playerName);

            if (added && !room.State.Started && room.State.Players.Count >= 2)
            {
                room.Start();
            }
        }

        if (!added) return false;

        await Groups.AddToGroupAsync(Context.ConnectionId, code);

        await Clients.Group(code).SendAsync("GameStarted", room.State);

        return true;
    }

    public async Task StartCapture(string code, int fromPlanetId, int toPlanetId)
    {
        var room = _gameManager.GetRoom(code);
        if (room == null) return;

        lock (room.SyncRoot)
        {
            room.StartCapture(Context.ConnectionId, fromPlanetId, toPlanetId);
        }

        await Clients.Group(code).SendAsync("StateUpdated", room.State);
    }
}