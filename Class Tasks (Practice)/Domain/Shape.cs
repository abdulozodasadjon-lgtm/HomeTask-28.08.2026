namespace Domain;

public abstract class Shape
{
    string? _description;
    public Shape(string description)
    {
        _description  = description;
    }
    public abstract void CalculateArea();
    public virtual string PrintDescription()
    {
        return $"Description: {_description}";
    }
}
