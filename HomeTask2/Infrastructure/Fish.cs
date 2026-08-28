using Domain;

namespace Infrastructure;

public class Fish : Animal, ISwimmable
{
    public Fish(string name, int age) : base(name, age)
    {
    }


    public override void MakeSound()
    {
        System.Console.WriteLine($"Blub, Blub");
    }


    public void Swim()
    {
        System.Console.WriteLine($"The fish is swimming.");
    }

}
