namespace Domain;

public class Teacher: Person
{
    public Teacher(){}
    public Teacher(int age): base(age)
    {
        
    }
        public void Explain()
    {
        Console.WriteLine($"I am explaining ...");
    }
}
