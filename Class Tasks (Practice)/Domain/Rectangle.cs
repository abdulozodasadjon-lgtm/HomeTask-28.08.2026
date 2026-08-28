namespace Domain;

public class Rectangle : Shape
{
    double _length;
    double _Width;
    public Rectangle(string description, double length, double width): base(description)
    {
        _length = length;
        _Width = width;
    }
    public override void CalculateArea()
    {
        System.Console.WriteLine($"Calculate Area of Rectangle: {_length * _Width}");
    }
    public override string PrintDescription()
    {
        return $"Description: Rectangle"; 
    }


}
