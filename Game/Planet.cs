namespace PlanetWar.Game;

public class Planet
{
    public int Id { get; set; }

    public float X { get; set; }
    public float Y { get; set; }

    public int Size { get; set; }

    //Main planets are starting/base planets
    public bool IsMain { get; set; }

    //Null means neutral/grey planet
    public string? OwnerId { get; set; }

    //How many points are still needed to capture this planet
    public float CapturePoints { get; set; }

    //Original/max capture points. Reset to this after capture
    public float MaxCapturePoints { get; set; }

    //How fast this planet captures others.
    //1 = once per second, 2 = twice per second, 0.5 = once every 2 seconds
    public float CaptureSpeed { get; set; }
}