int choice = 0;

do
{
    Console.WriteLine("""
    1. Add
    2. Subtract
    3. Multiply
    4. Divide
    5. Exit
    """);
    choice = int.Parse(Console.ReadLine());

int firstNumber = 0;
int secondNumber = 0;

if (choice >= 1 && choice <= 4)
    {
        Console.WriteLine("Please write your first number: ");
        firstNumber = int.Parse(Console.ReadLine());

        Console.WriteLine("Please write your second number: ");
        secondNumber = int.Parse(Console.ReadLine());
    }

    switch (choice)
    {
        case 1:            
            Console.WriteLine($"Result: {Add(firstNumber,secondNumber)}");
            break;
        case 2:            
            Console.WriteLine($"Result: {Subtract(firstNumber,secondNumber)}");
            break;
        case 3:            
            Console.WriteLine($"Result: {Multiply(firstNumber,secondNumber)}");
            break;
        case 4:            
            Console.WriteLine($"Result: {Divide(firstNumber,secondNumber)}");
            break;
        case 5:
            Console.WriteLine("Thank you for using the calculator");
            break;
        default:
            Console.WriteLine("Choice not valid");
            break;
    }
}
while (choice != 5);

static int Add(int a, int b)
{
    return a + b;
}

static int Subtract(int a, int b)
{
    return a - b;
}

static int Multiply(int a, int b)
{
    return a * b;
}

static int Divide(int a, int b)
{
    return a / b;
}