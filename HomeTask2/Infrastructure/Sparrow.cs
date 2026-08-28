using Domain;

namespace Infrastructure;

public class Sparrow : Animal, IFlyable
{
    public Sparrow(string name, int age) : base(name, age)
    {
    }

    public void Fly()
    {
        System.Console.WriteLine($"The sparrow is flying.");
    }

    public override void MakeSound()
    {
        System.Console.WriteLine($"Chirp, Chirp");
    }

}
