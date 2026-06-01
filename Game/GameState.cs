namespace PlanetWar.Game;

public class GameState
{
    public List<Player> Players { get; set; } = new();
    public List<Planet> Planets { get; set; } = new();
    public List<CaptureLink> CaptureLinks { get; set; } = new();

    public bool Started { get; set; }
    public string? WinnerId { get; set; }
}