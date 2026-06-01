using Microsoft.AspNetCore.SignalR;
using PlanetWar.Hubs;

namespace PlanetWar.Services;

public class GameLoopService : BackgroundService
{
    private readonly GameManager _gameManager;
    private readonly IHubContext<GameHub> _hubContext;

    public GameLoopService(GameManager gameManager, IHubContext<GameHub> hubContext)
    {
        _gameManager = gameManager;
        _hubContext = hubContext;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)//основний цикл гри, який оновлює стан кожної кімнати та надсилає оновлення клієнтам
    {
        var lastUpdate = DateTime.UtcNow;

        while (!stoppingToken.IsCancellationRequested)
        {
            var now = DateTime.UtcNow;
            var deltaTime = (float)(now - lastUpdate).TotalSeconds;
            lastUpdate = now;

            foreach (var room in _gameManager.Rooms.Values.ToList())
            {
                bool shouldBroadcast = false;

                lock (room.SyncRoot)
                {
                    if (room.State.Started && room.State.WinnerId == null)
                    {
                        room.Update(deltaTime);
                        shouldBroadcast = true;
                    }
                }

                if (shouldBroadcast)
                {
                    await _hubContext.Clients
                        .Group(room.Code)
                        .SendAsync("StateUpdated", room.State, stoppingToken);
                }
            }

            await Task.Delay(100, stoppingToken);
        }
    }
}