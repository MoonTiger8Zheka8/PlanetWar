using PlanetWar.Hubs;
using PlanetWar.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSignalR();

builder.Services.AddSingleton<GameManager>();
builder.Services.AddHostedService<GameLoopService>();

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapHub<GameHub>("/gamehub");

app.Run();

public class GameManager
{
    public Dictionary<string, PlanetWar.Game.GameRoom> Rooms { get; } = new();

    public string CreateRoom(string hostConnectionId, string hostName)//створення кімнати з унікальним кодом для приєднання інших гравців
    {
        string code;

        do
        {
            code = Random.Shared.Next(1000, 9999).ToString();
        }
        while (Rooms.ContainsKey(code));

        Rooms[code] = new PlanetWar.Game.GameRoom(code, hostConnectionId, hostName);
        return code;
    }

    public PlanetWar.Game.GameRoom? GetRoom(string code)
    {
        Rooms.TryGetValue(code, out var room);
        return room;
    }
}