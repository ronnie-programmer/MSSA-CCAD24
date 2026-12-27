// write a c# program to print the result of dividing two numbers print the quotient 
// and the remainder as well get the input from the user

Console.WriteLine("Please enter the first number ");
int firstNumber = int.Parse(Console.ReadLine());

Console.WriteLine("Please enter the second number");
int secondNumber = int.Parse(Console.ReadLine());

int quotient = firstNumber / secondNumber;
int remainder = firstNumber % secondNumber;

Console.WriteLine($"Your result is {quotient} and the remainder is {remainder}");