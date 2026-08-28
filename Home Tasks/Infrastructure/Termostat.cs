namespace Infrastructure;

public class Termostat : IDevice
{
    public int Temperature;
    public void TurnOff()
    {
        System.Console.WriteLine($"The Termostat was turned off.");
    }

    public void TurnOn()
    {
        System.Console.WriteLine($"The Termostat was turned on.\nNormal temperature: {Temperature}");
    }
    public void UmenshatTemperature(int num)
    {
        if(num > 0 && (Temperature - num) > 10)
        {
            Temperature -= num;
            System.Console.WriteLine($"Sucessefull");
            System.Console.WriteLine($"Temperature: {Temperature}");
        }
        else
        {
            System.Console.WriteLine("Error!");
        }
    }
    public void WithdrawTemperature(int num)
    {
        if(num > 0 && (Temperature + num) < 50)
        {
            Temperature += num;
            System.Console.WriteLine($"Sucessefull");
            System.Console.WriteLine($"Temperature: {Temperature}");
        }
        else
        {
            System.Console.WriteLine("Error!");
        }
    }
    public void GetTemperature()
    {
        System.Console.WriteLine($"Temperature: {Temperature}");
    }
}
