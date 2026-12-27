LinkedList<House> street = new LinkedList<House>();
street.Add(new House { HouseNumber = 101, Address = "101 Oak St" });
street.Add(new House { HouseNumber = 202, Address = "202 Pine St" });
street.Add(new House { HouseNumber = 303, Address = "303 Elm St" });

Console.WriteLine("All houses:");
street.PrintAll();

Console.WriteLine("\nSearch for 202:");
House found = street.FindByNumber(202);
Console.WriteLine(found != null ? found.ToString() : "Not found");

class House
{
    public int HouseNumber { get; set; }
    public string Address { get; set; }
    public override string ToString() => $"House {HouseNumber}: {Address}";
}

class LinkedListNode<T>
{
    public T Value { get; set; }
    public LinkedListNode<T> Next { get; set; }    // the KEY: Next is another node
    public LinkedListNode(T value) { Value = value; }
}

class LinkedList<T>
{
    public LinkedListNode<T> Head { get; set; }

    public void Add(T value)
    {
        LinkedListNode<T> newNode = new LinkedListNode<T>(value);
        if (Head == null) { Head = newNode; return; }

        LinkedListNode<T> current = Head;
        while (current.Next != null) current = current.Next;   // walk to the end
        current.Next = newNode;
    }

    public void PrintAll()
    {
        LinkedListNode<T> current = Head;
        while (current != null)
        {
            Console.WriteLine(current.Value);
            current = current.Next;
        }
    }

    public House FindByNumber(int number)
    {
        LinkedListNode<T> current = Head;
        while (current != null)
        {
            if (current.Value is House h && h.HouseNumber == number) return h;
            current = current.Next;
        }
        return null;
    }
}