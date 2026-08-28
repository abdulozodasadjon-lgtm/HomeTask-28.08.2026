namespace Domain;

public abstract class Animal
{
    public string? Name {get;set;}
    public int Age {get;set;}
    public Animal(string name, int age)
    {
        Name = name;
        Age = age;
    }
    public abstract void MakeSound();
    public virtual void GetAnimal()
    {
        System.Console.WriteLine($"Name: {Name}, Age: {Age}");
    }
}
