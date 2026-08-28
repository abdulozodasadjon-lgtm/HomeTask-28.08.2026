namespace Domain;

public class Rectangle: Shape
{
 public double Length;
 public double Width;
 public Rectangle (string color, double length, double width): base(color)
    {
        Length = length;
        Width = width;
    }   
}
