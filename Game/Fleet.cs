namespace PlanetWar.Game;

public class Fleet
{
    public string OwnerId { get; set; } = "";
    public int FromPlanetId { get; set; }
    public int ToPlanetId { get; set; }
    public int Units { get; set; }

    public float X { get; set; }
    public float Y { get; set; }
    public float Speed { get; set; } = 80f;
}