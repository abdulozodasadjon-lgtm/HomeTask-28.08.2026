namespace Domain;

public class Person
{
    public int Age;
    public Person(){}
    public Person(int age)
    {
        Age = age;
    }
    public void Greets()
    {
        Console.WriteLine($"Hello!");
    }
    public void SetAge(int age)
    {
        Age = age;
    }
}
