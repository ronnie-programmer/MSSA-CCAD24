Console.Write("Enter the bill amount: ");
decimal bill = decimal.Parse(Console.ReadLine());

Console.Write("Enter the tip percentage (e.g. 15): ");
decimal tipPercent = decimal.Parse(Console.ReadLine()) / 100;

decimal tip = bill * tipPercent;
decimal total = bill + tip;

Console.WriteLine($"Bill: {bill:C}");
Console.WriteLine($"Tip percentage: {tipPercent:P}");
Console.WriteLine($"Tip amount: {tip:C}");
Console.WriteLine($"Total: {total:C}");