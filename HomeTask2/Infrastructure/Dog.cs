using Domain;

namespace Infrastructure;

public class Dog : Animal
{
    public Dog(string name, int age) : base(name, age)
    {
    }


    public override void MakeSound()
    {
        System.Console.WriteLine($"Gav, Gav");
    }
}
