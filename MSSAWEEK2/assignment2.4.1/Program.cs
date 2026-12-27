Console.Write("Input the number of elements to be stored in the array : ");
int n = int.Parse(Console.ReadLine());

int[] arr = new int [n];
int sum = 0;

Console.WriteLine($"Input {n} elements in the array :");
for (int i = 0; i < n; i++)
{
    Console.Write($"elements - {i} : ");
    arr[i] = int.Parse(Console.ReadLine());
    sum += arr[i];
}

Console.WriteLine($"Sum of all elements stored in the array is : {sum}");