// 1.3.2 - Ways to declare arrays + Arrays class properties and methods

int[] a = new int[3];
a[0] = 10; a[1] = 20; a[2] = 30;
int[] b = new int[3] {5,1,9};
int[] c = new int[] {7,3,8,2};
int[] d = {4,6,2};

Console.WriteLine("a:" + string.Join(", ", a));
Console.WriteLine("b:" + string.Join(", ", b));
Console.WriteLine("c:" + string.Join(", ", c));
Console.WriteLine("d:" + string.Join(", ", d));

Console.WriteLine($"Length of c: {c.Length}");
Console.WriteLine($"Rank (dimensions) of c: {c.Rank}");

Array.Sort(c);
Console.WriteLine("c sorted: " + string.Join(", ", c));
Console.WriteLine($"Index of 8 in c: {Array.IndexOf(c, 8)}");
Console.WriteLine($"Max of d: {d.Max()}");
Array.Clear(a);
Console.WriteLine("a after Clear: " + string.Join(", ", a));