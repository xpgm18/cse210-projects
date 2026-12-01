using System;
public class Square : Shape
{
    private double _side;
    public Square(string color, double side) : base(color)
    {
        _side = side;
    }
    public override double CalculateArea()
    {
        return _side * _side;
    }
    public void SetSide(double side)
    {
        _side = side;
    }
    public double GetSide()
    {
        return _side;
    }
}