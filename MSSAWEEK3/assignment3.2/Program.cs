// 1. Print a 3x3 2-D array with pipes
int[,] grid = { { 1, 2, 3 }, { 4, 5, 6 }, { 7, 8, 9 } };
Console.WriteLine("1. 3x3 array:");
for (int r = 0; r < 3; r++)
{
    Console.WriteLine($"| {grid[r, 0]} | {grid[r, 1]} | {grid[r, 2]} |");
}

// 2. Add two 2x2 matrices
int[,] a = { { 1, 2 }, { 3, 4 } };
int[,] b = { { 5, 6 }, { 7, 8 } };
Console.WriteLine("\n2. Matrix A + B:");
for (int r = 0; r < 2; r++)
{
    Console.WriteLine($"{a[r, 0] + b[r, 0]} {a[r, 1] + b[r, 1]}");
}

// 3. Overload + and - for Circle areas
Circle c1 = new Circle(3);
Circle c2 = new Circle(2);
Console.WriteLine($"\n3. Area c1: {c1.Area:F2}, c2: {c2.Area:F2}");
Console.WriteLine($"   c1 + c2 area: {(c1 + c2).Area:F2}");
Console.WriteLine($"   c1 - c2 area: {(c1 - c2).Area:F2}");

// 4. Total and average of 4 numbers (hard-coded, per John)
int[] nums = { 10, 20, 30, 40 };
int total = 0;
foreach (int n in nums) total += n;
Console.WriteLine($"\n4. Total: {total}, Average: {total / 4.0}");

// 5. Search: return the index, or -1 if not found
int[] data = { 4, 8, 15, 16, 23, 42 };
Console.WriteLine($"\n5. Index of 15: {Search(data, 15)}");
Console.WriteLine($"   Index of 99: {Search(data, 99)}");

static int Search(int[] arr, int x)
{
    for (int i = 0; i < arr.Length; i++)
    {
        if (arr[i] == x) return i;
    }
    return -1;
}

class Circle
{
    public double Area { get; set; }

    public Circle(double radius)
    {
        Area = Math.PI * radius * radius;
    }

    private Circle() { }

    public static Circle operator +(Circle x, Circle y)
    {
        return new Circle { Area = x.Area + y.Area };
    }

    public static Circle operator -(Circle x, Circle y)
    {
        return new Circle { Area = x.Area - y.Area };
    }
}