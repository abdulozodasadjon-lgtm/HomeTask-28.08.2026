
namespace Infrastructure;

public class Lock : IDevice
{
    public int Pin_code;
    public void TurnOff()
    {
        System.Console.WriteLine($"The lock was turned off.");
    }

    public void TurnOn()
    {
        System.Console.WriteLine($"The lock was turned on.");
    }
    public void OpenWithPinCode(int pincode)
    {
        if(Pin_code == pincode)
        {
            System.Console.WriteLine($"Pin-code is correct. Thanks!");
        }
        else
        {
            System.Console.WriteLine($"Uncorrect password!");
        }
    }
}
