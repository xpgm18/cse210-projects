using System;
public class Rectangle : Shape
{
    private double _length;
    private double _width;
    public Rectangle(string color, double length, double width) : base(color)
    {
        _width = width;
        _length = length;
    }
    public override double CalculateArea()
    {
        return _width * _length;
    }
    public void SetWidth(double width)
    {
        _width = width;
    }
    public void SetLength(double length)
    {
        _length = length;
    }
    public double GetWidth()
    {
        return _width;
    }
    public double GetLength()
    {
        return _length;
    }
}
