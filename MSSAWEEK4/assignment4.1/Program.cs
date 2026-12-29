Dictionary<string, Person> book = new Dictionary<string, Person>();
book["Alice"] = new Person { Name = "Alice", Phone = "555-0101", Address = "1 Oak St" };
book["Bob"]   = new Person { Name = "Bob",   Phone = "555-0102", Address = "2 Pine St" };

bool running = true;
while (running)
{
    Console.WriteLine("\n1. Show all  2. Add  3. Delete  4. Search  5. Exit");
    Console.Write("Choose: ");
    string choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            foreach (Person p in book.Values) Console.WriteLine(p);
            break;

        case "2":
            Console.Write("Name: ");    string name = Console.ReadLine();
            Console.Write("Phone: ");   string phone = Console.ReadLine();
            Console.Write("Address: "); string address = Console.ReadLine();
            book[name] = new Person { Name = name, Phone = phone, Address = address };
            Console.WriteLine($"{name} added.");
            break;

        case "3":
            Console.Write("Name to delete: ");
            string del = Console.ReadLine();
            if (book.ContainsKey(del))
            {
                Console.Write($"Are you sure you want to delete {del}? (y/n): ");
                if (Console.ReadLine().ToLower() == "y")
                {
                    book.Remove(del);
                    Console.WriteLine($"{del} deleted.");
                }
                else Console.WriteLine("Delete cancelled.");
            }
            else Console.WriteLine("Not found.");
            break;

        case "4":
            Console.Write("Name to search: ");
            string find = Console.ReadLine();
            if (book.TryGetValue(find, out Person found)) Console.WriteLine(found);
            else Console.WriteLine("Not found.");
            break;

        case "5":
            running = false;
            break;

        default:
            Console.WriteLine("Invalid choice.");
            break;
    }
}

class Person
{
    public string Name { get; set; }
    public string Phone { get; set; }
    public string Address { get; set; }
    public override string ToString() => $"{Name} | {Phone} | {Address}";
}