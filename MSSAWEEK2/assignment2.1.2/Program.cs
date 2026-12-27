Console.WriteLine("1. Add 2 ints   2. Add 3 decimals   3. Multiply 2 floats   4. Multiply 3 floats");
Console.Write("Choose: ");
int choice = int.Parse(Console.ReadLine());

switch (choice)
{
    case 1: Console.WriteLine(Maths.Add(3, 4)); break;
    case 2: Console.WriteLine(Maths.Add(1.5m, 2.5m, 3.5m)); break;
    case 3: Console.WriteLine(Maths.Multiply(2.5f, 4f)); break;
    case 4: Console.WriteLine(Maths.Multiply(2f, 3f, 4f)); break;
    default: Console.WriteLine("Invalid choice"); break;
}

class Maths
{
    public static int Add(int a, int b) { return a + b; }
    public static decimal Add(decimal a, decimal b, decimal c) { return a + b + c; }
    public static float Multiply(float a, float b) { return a * b; }
    public static float Multiply(float a, float b, float c) { return a * b * c; }
}