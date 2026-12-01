using System;

class Program
{
    static void Main(string[] args)
    {
        // Console.WriteLine("Hello World! This is the Shapes Project.");
        List<Shape> shapes = new List<Shape>();
        Square s1 = new Square("Yellow", 25);
        Square s2 = new Square("Green", 6.25);
        Circle c1 = new Circle("Green", 1);
        Circle c2 = new Circle("Red", 500);
        Rectangle r1 = new Rectangle("Pink",50,30);
        Rectangle r2 = new Rectangle("Blue", 10, 5);
        shapes.Add(s1);
        shapes.Add(s2);
        shapes.Add(c1);
        shapes.Add(c2);
        shapes.Add(r1);
        shapes.Add(r2);

        foreach (Shape s in shapes)
        {
            double area = s.CalculateArea();
            string color = s.GetColor();
            Console.WriteLine($"The shape with {color} has an area of {area}");
        }
    }
}