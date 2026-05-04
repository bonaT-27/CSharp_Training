//main program
Shape shape = new Circle { Radius = 5 };
Console.WriteLine($"Area of the circle: {shape.Area():F2}   ");
abstract class Shape
{
    public abstract double Area();
}
class Circle : Shape
{
    public double Radius { get; set; }
    public override double Area() => Math.PI * Radius * Radius;
}