using System;

abstract class Shape
{
    public string Color { get; }

    protected Shape(string color) => Color = color;

    public abstract double Area();

    public void DisplayColor() => Console.WriteLine("Color: " + Color);
}

interface IDrawable
{
    void Draw();
    void Resize(double factor) => Console.WriteLine("Resizing by factor: " + factor);
}

interface IPrintable
{
    void Print();
}

class Circle : Shape, IDrawable, IPrintable
{
    public double Radius { get; }

    public Circle(string color, double radius) : base(color) => Radius = radius;

    public override double Area() => Math.PI * Radius * Radius;

    public void Draw() => Console.WriteLine($"Drawing circle with radius {Radius}");

    public void Print() => Console.WriteLine($"Printing circle: area = {Area():F2}");
}

class Rectangle : Shape, IDrawable
{
    public double Width { get; }
    public double Height { get; }

    public Rectangle(string color, double width, double height) : base(color)
    {
        Width = width;
        Height = height;
    }

    public override double Area() => Width * Height;

    public void Draw() => Console.WriteLine($"Drawing rectangle {Width}x{Height}");
}

class AbstractVsInterface
{
    static void Main()
    {
        Circle circle = new Circle("Red", 5);
        circle.DisplayColor();
        circle.Draw();
        circle.Print();
        Console.WriteLine($"Area: {circle.Area():F2}");

        Console.WriteLine();

        Rectangle rect = new Rectangle("Blue", 4, 6);
        rect.DisplayColor();
        rect.Draw();
        Console.WriteLine($"Area: {rect.Area()}");
    }
}
