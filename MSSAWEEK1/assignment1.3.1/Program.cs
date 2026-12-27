// calculate the area of a triangle a square an a rectangle write 3 different functions one for each shape
// that take the dimensions and display the area you may create menus
  
Console.WriteLine("1. Triangle  2. Square  3. Rectangle");
Console.Write("Choose a shape: ");
int choice = int.Parse(Console.ReadLine());

switch (choice)
{
    case 1:
        Console.Write("Base: ");
        double b = double.Parse(Console.ReadLine());
        Console.Write("Height: ");
        double h = double.Parse(Console.ReadLine());
        TriangleArea(b, h);
        break;

    case 2:
        Console.Write("Side: ");
        double side = double.Parse(Console.ReadLine());
        SquareArea(side);
        break;

    case 3:
        Console.Write("Length: ");
        double length = double.Parse(Console.ReadLine());
        Console.Write("Width: ");
        double width = double.Parse(Console.ReadLine());
        RectangleArea(length, width);
        break;

    default:
        Console.WriteLine("Invalid choice");
        break;
}

static void TriangleArea(double b, double h)
{
    Console.WriteLine($"Area of triangle: {0.5 * b * h}");   
}

static void SquareArea(double side)
{
    Console.WriteLine($"Area of square: {side * side}");   
}

static void RectangleArea(double length, double width)
{
    Console.WriteLine($"Area of rectangle: {length * width}");   
}
