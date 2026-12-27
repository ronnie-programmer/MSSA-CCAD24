Point point1 = new Point();
Point point2 = new Point();

point1.X = 5;
point1.Y = 2;
point2.X = 3;
point2.Y = 4;

if (point1.X > point2.X)
{
    Console.WriteLine("P2 is to the right of P1");
}
else if (point1.X < point2.X)
{
    Console.WriteLine("P2 is to the left of P1");
}
else
{
    Console.WriteLine("P2 is on the same axis as P1");
}

struct Point
{
    public int X;
    public int Y;
}