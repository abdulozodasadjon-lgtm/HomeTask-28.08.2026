using Domain;

namespace Infrastructure;

public class Duck : Animal, IFlyable, ISwimmable
{
    public Duck(string name, int age) : base(name, age)
    {
    }


    public void Fly()
    {
        System.Console.WriteLine($"The duck is flying.");
    }

    public override void MakeSound()
    {
        System.Console.WriteLine($"Quack, Quack");
    }

    public void Swim()
    {
        System.Console.WriteLine($"The duck is swimming.");
    }

}
