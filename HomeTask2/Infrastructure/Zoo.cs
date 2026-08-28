using System.Runtime.InteropServices.Marshalling;
using Domain;

namespace Infrastructure;

public class Zoo
{
    List<Animal> animals = new List<Animal>(){};
    public void AddAnimal(Animal animal)
    {
        animals.Add(animal);
    }
    public void PerformActivities(int cnt)
    {
        foreach (var item in animals)
        {
            System.Console.WriteLine($"Animal {cnt}");
            item.MakeSound();
            if(item is IFlyable flyable)
            {
                flyable.Fly();
            }
            if(item is ISwimmable swimmable)
            {
                swimmable.Swim();
            }
        }
    }
    public void PrintCapabilityReport(int cnt)
    {
        List<Animal> both = [];
        List<Animal> swim = [];
        List<Animal> fly = [];
        List<Animal> noone = [];
        foreach (Animal _animal in animals)
        {
            bool isSwimmable = _animal is ISwimmable;
            bool isFlyable = _animal is IFlyable;

            if(isSwimmable == true && isFlyable == true)
            {
                both.Add(_animal);
            }
            else if(isSwimmable == true && isFlyable != true)
            {
                swim.Add(_animal);
            }
            else if(isSwimmable != true && isFlyable)
            {
                fly.Add(_animal);
            }
            else
            {
                noone.Add(_animal);
            }
        }
        cnt = 1;
        System.Console.WriteLine();
        System.Console.WriteLine();
        System.Console.WriteLine($"The animmals, which can fly and swim: ");
        foreach (Animal animal in both)
        {
            System.Console.WriteLine($"Animal {cnt}\nName: {animal.Name}  \nAge: {animal.Age}");
            cnt ++;
        }
        cnt = 1;
System.Console.WriteLine();
        System.Console.WriteLine();
        System.Console.WriteLine($"The animmals, which can only swim: ");
        foreach (Animal animal in swim)
        {
            System.Console.WriteLine($"Animal {cnt}\nName: {animal.Name}  \nAge: {animal.Age}");
            cnt ++;
        }
        cnt = 1;
        System.Console.WriteLine();
        System.Console.WriteLine();
        System.Console.WriteLine($"The animmals, which can only fly: ");
        foreach (Animal animal in fly)
        {
            System.Console.WriteLine($"Animal {cnt}\nName: {animal.Name}  \nAge: {animal.Age}");
            cnt ++;
        }
        cnt = 1;
        System.Console.WriteLine();
        System.Console.WriteLine();
        System.Console.WriteLine($"The animmals, which can't swim, and fly: ");
        foreach (Animal animal in noone)
        {
            System.Console.WriteLine($"Animal {cnt}\nName: {animal.Name}  \nAge: {animal.Age}");
            cnt ++;
        }
    }
}
