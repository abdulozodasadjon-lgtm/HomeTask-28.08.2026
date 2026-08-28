namespace Domain;

public class Circle: Shape
{
    double _radius;
    public Circle(string description, double radius): base(description)
    {
        _radius = radius;
    }

    public override void CalculateArea()
    {
        System.Console.WriteLine($"CalculateArea of Circle: {_radius *  _radius * Math.PI}");
    }
    public override string PrintDescription()
    {
        return $"Description: Circle";
    }

}
