ICalculator calc = new MathMethods();

Console.Write("First number: ");
double a = double.Parse(Console.ReadLine());
Console.Write("Second number: ");
double b = double.Parse(Console.ReadLine());

Console.WriteLine($"Add: {calc.Add(a, b)}");
Console.WriteLine($"Subtract: {calc.Subtract(a, b)}");
Console.WriteLine($"Multiply: {calc.Multiply(a, b)}");
Console.WriteLine($"Divide: {calc.Divide(a, b)}");

interface ICalculator
{
    double Add(double a, double b);
    double Subtract(double a, double b);
    double Multiply(double a, double b);
    double Divide(double a, double b);
}

class MathMethods : ICalculator
{
    public double Add(double a, double b) { return a + b; }
    public double Subtract(double a, double b) { return a - b; }
    public double Multiply(double a, double b) { return a * b; }
    public double Divide(double a, double b) { return a / b; }
}