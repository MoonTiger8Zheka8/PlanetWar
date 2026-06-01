namespace PlanetWar.Game;

public class CaptureLink
{
    public string OwnerId { get; set; } = "";
    public int FromPlanetId { get; set; }
    public int ToPlanetId { get; set; }

    public float TickProgress { get; set; }
    public int PulseCounter { get; set; }
}