namespace Infrastructure;

public class Lamp : IDevice
{
    public string? IsLight;
    public int Mode;
    public void TurnOff()
    {
        System.Console.WriteLine($"In the room Dark.");
        IsLight = "Dark";
    }

    public void TurnOn()
    {
        System.Console.WriteLine($"In the room Bright.");
    }
    public void ChangeBrightToMiddle()
    {
        System.Console.WriteLine($"In the room Middle-Bright.");
    }
}
