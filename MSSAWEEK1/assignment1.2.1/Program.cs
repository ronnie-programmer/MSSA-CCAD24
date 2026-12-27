// ask for two whole numbers and say whether they are equal 

// ask for two numbers if they are equal print 5 and 5 are equal
// print 5 and 15 are not equal

Console.WriteLine("Please enter the first number");
int firstNumber = int.Parse(Console.ReadLine());

Console.WriteLine("Please enter the second number");
int secondNumber = int.Parse(Console.ReadLine());

if (firstNumber == secondNumber)
{
    Console.WriteLine($"{firstNumber} and {secondNumber} are equal");
}
else
{
    Console.WriteLine($"{firstNumber} and {secondNumber} are not equal");
}