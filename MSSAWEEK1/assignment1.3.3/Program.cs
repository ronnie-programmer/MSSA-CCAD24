// 1.3.3 - Read n values into an array, print them, then print in reverse

Console.Write("Input the number of elements to store in the array: ");
int n = int.Parse(Console.ReadLine());
int [] arr = new int[n];

for (int i = 0; i < n; i++)
{
    Console.Write($"element - {i} : ");
    arr[i] = int.Parse(Console.ReadLine());
}

Console.Write("The values store into the array are: ");
for (int i = 0; i < n; i++)
{
    Console.Write(arr[i] + " ");
}
Console.WriteLine();

Console.Write("The values store into the array in the reverse are : ");
for (int i = n - 1; i >=0; i--)

{
    Console.Write(arr[i] + " ");
}
Console.WriteLine();