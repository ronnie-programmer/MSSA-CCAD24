Console.Write("Choose a shape (1 = Circle, 2 = Square): ");
int choice = int.Parse(Console.ReadLine());
Console.Write("Color: ");
string color = Console.ReadLine();

Shape shape;
if (choice == 1)
{
    Console.Write("Radius: ");
    double r = double.Parse(Console.ReadLine());
    shape = new Circle(1, "Circle", color, r);
}
else
{
    Console.Write("Side: ");
    double s = double.Parse(Console.ReadLine());
    shape = new Square(2, "Square", color, s);
}

Console.WriteLine($"{shape.Name} (id {shape.Id}, {shape.Color}) area: {shape.CalculateArea():F2}");

abstract class Shape
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Color { get; set; }

    public abstract double CalculateArea();
}

class Circle : Shape
{
    public double Radius { get; set; }

    public Circle(int id, string name, string color, double radius)
    {
        Id = id; Name = name; Color = color; Radius = radius;
    }

    public override double CalculateArea()
    {
        return Math.PI * Radius * Radius;
    }
}

class Square : Shape
{
    public double Side { get; set; }

    public Square(int id, string name, string color, double side)
    {
        Id = id; Name = name; Color = color; Side = side;
    }

    public override double CalculateArea()
    {
        return Side * Side;
    }
}