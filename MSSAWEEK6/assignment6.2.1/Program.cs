MyStack stack = new MyStack();
stack.Push(10);
stack.Push(20);
stack.Push(30);
Console.WriteLine($"Popped: {stack.Pop()}");   // 30 - last in, first out
Console.WriteLine($"Popped: {stack.Pop()}");   // 20
Console.WriteLine($"Popped: {stack.Pop()}");   // 10
Console.WriteLine($"Popped: {stack.Pop()}");   // empty

class Node
{
    public int Value;
    public Node Next;
    public Node(int value) { Value = value; }
}

class MyStack
{
    private Node top;

    public void Push(int value)
    {
        Node newNode = new Node(value);
        newNode.Next = top;     // new node points at the old top
        top = newNode;          // new node becomes the top
    }

    public string Pop()
    {
        if (top == null) return "stack is empty";
        int value = top.Value;
        top = top.Next;         // remove the top
        return value.ToString();
    }
}