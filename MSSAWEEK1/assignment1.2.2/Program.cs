// the first 10 natural number is :
// make the jar above the loop 
// write a for loop from 1 to 10 inside it:
// print i with a space in the console.write
// drop i into the jar 
// after the loop print the sum is : with the total using $

Console.WriteLine("The first 10 natural number is: ");

int sum = 0 ;

for (int i = 1; i <= 10; i++)
{
    Console.Write( i + " " );
    sum = sum + i;
}

Console.WriteLine();

Console.WriteLine($"The sum is : {sum}");