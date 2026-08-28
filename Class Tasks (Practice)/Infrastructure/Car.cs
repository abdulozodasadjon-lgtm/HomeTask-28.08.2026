using System.Reflection.Metadata;

namespace Infrastructure;

public class Car : IMovable
{
    string? _color;
    double _speed;
    string? _model;
    public Car(string color, double speed, string model)
    {
        _color = color;
        _speed = speed;
        _model = model;
    }
    public void MoveLeft()
    {
        System.Console.WriteLine($"The car called {_model} is moving left.");
    }

    public void MoveRight()
    {
        System.Console.WriteLine($"The car called {_model} is moving right.");
    }

}
