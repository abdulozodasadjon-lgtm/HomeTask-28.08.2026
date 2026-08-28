namespace Domain;

public class Student: Person
{
    public Student(){}
    public Student(int age): base(age)
    {
    }
    public void Study()
    {
        Console.WriteLine($"I am studying");
    }
    public void ShowAge()
    {
        Console.WriteLine($"I am {Age} years old.");
    }
}
