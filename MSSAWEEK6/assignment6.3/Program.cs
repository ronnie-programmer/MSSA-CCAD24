Queue<Call> callQueue = new Queue<Call>();

// Calls come in (enqueue)
callQueue.Enqueue(new Call(1, "Alice", "555-0101"));
callQueue.Enqueue(new Call(2, "Bob", "555-0102"));
callQueue.Enqueue(new Call(3, "Carla", "555-0103"));
Console.WriteLine($"Calls waiting: {callQueue.Count}\n");

// Agents answer calls (dequeue) - first in, first out
while (callQueue.Count > 0)
{
    Call next = callQueue.Dequeue();
    Console.WriteLine($"Dequeued call #{next.Id}: {next.CallerName} ({next.Phone}) at {next.CallTime:T}");
}

Console.WriteLine($"\nCalls waiting: {callQueue.Count}");

class Call
{
    public int Id { get; set; }
    public string CallerName { get; set; }
    public string Phone { get; set; }
    public DateTime CallTime { get; set; }

    public Call(int id, string callerName, string phone)
    {
        Id = id;
        CallerName = callerName;
        Phone = phone;
        CallTime = DateTime.Now;
    }
}