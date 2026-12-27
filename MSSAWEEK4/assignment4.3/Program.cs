// 1. Electricity bill - if / else-if chain
Console.Write("Units consumed: ");
int units = int.Parse(Console.ReadLine());
double rate;
if (units < 200) rate = 1.20;
else if (units < 400) rate = 1.50;
else if (units < 600) rate = 1.80;
else rate = 2.00;
double bill = units * rate;
Console.WriteLine($"Rate: {rate:C} per unit, Bill: {bill:C}");

// 2. Frequency of each element - Dictionary
int[] arr = { 25, 12, 43, 25, 12, 7 };
Dictionary<int, int> counts = new Dictionary<int, int>();
foreach (int n in arr)
{
    if (counts.ContainsKey(n)) counts[n]++;
    else counts[n] = 1;
}
Console.WriteLine("\nFrequency of each element:");
foreach (var pair in counts)
{
    Console.WriteLine($"{pair.Key} occurs {pair.Value} time(s)");
}

// 3. Unique elements = the ones that appear exactly once
Console.Write("\nUnique elements: ");
foreach (var pair in counts)
{
    if (pair.Value == 1) Console.Write(pair.Key + " ");
}
Console.WriteLine();
