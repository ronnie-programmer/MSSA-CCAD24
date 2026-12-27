Console.Write("Name: ");
string name = Console.ReadLine();
Console.Write("Age: ");
string age = Console.ReadLine();
Console.Write("Address: ");
string address = Console.ReadLine();

using (StreamWriter writer = new StreamWriter("person.txt"))
{
    writer.WriteLine(name);
    writer.WriteLine(age);
    writer.WriteLine(address);
}

Console.WriteLine("\nReading back from person.txt:");
using (StreamReader reader = new StreamReader("person.txt"))
{
    string line;
    while ((line = reader.ReadLine()) != null)
    {
        Console.WriteLine(line);
    }
}