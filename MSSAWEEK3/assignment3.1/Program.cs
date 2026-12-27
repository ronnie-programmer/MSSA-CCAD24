using System.Text;

EvenNumbers();
LeapYear(2024);
LeapYear(1900);
CountSpaces("the quick brown fox");
ZeroFirstPair(new int[] { 1, 0, 1, 1, 0, 1, 1 });

// 1. Even numbers 2 to 98 using StringBuilder
static void EvenNumbers()
{
    StringBuilder sb = new StringBuilder();
    for (int i = 2; i <= 98; i += 2)
    {
        sb.Append(i + " ");
    }
    Console.WriteLine("Even numbers: " + sb.ToString());
}

// 2. Leap year: check 400, then 100, then 4 - in that order
static void LeapYear(int year)
{
    bool leap;
    if (year % 400 == 0) leap = true;
    else if (year % 100 == 0) leap = false;
    else if (year % 4 == 0) leap = true;
    else leap = false;
    Console.WriteLine($"{year} is a leap year: {leap}");
}

// 3. Count the spaces in a string
static void CountSpaces(string text)
{
    int count = 0;
    foreach (char c in text)
    {
        if (c == ' ') count++;
    }
    Console.WriteLine($"Spaces in \"{text}\": {count}");
}

// 4. Change ONLY the first pair of consecutive 1s to 0s
static void ZeroFirstPair(int[] arr)
{
    for (int i = 0; i < arr.Length - 1; i++)
    {
        if (arr[i] == 1 && arr[i + 1] == 1)
        {
            arr[i] = 0;
            arr[i + 1] = 0;
            break;
        }
    }
    Console.WriteLine("After zeroing first pair: " + string.Join(", ", arr));
}