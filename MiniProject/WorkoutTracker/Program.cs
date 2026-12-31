// Exercises - stored in a Dictionary, looked up by menu number
Dictionary<int, Exercise> exercises = new Dictionary<int, Exercise>
{
    { 1, new Exercise("Push-ups", "reps", false) },
    { 2, new Exercise("Sit-ups", "reps", false) },
    { 3, new Exercise("1.5-mile run", "minutes", true) },
    { 4, new Exercise("Plank", "minutes", false) }
};

// Sample data (hard-coded, no database)
WorkoutLog log = new WorkoutLog();
log.Add(new WorkoutEntry(new DateTime(2026, 12, 21), exercises[1], 35));
log.Add(new WorkoutEntry(new DateTime(2026, 12, 23), exercises[1], 42));
log.Add(new WorkoutEntry(new DateTime(2026, 12, 21), exercises[3], 13.5));
log.Add(new WorkoutEntry(new DateTime(2026, 12, 28), exercises[3], 12.8));

bool running = true;
while (running)
{
    Console.WriteLine("\n=== BMT Workout Tracker ===");
    Console.WriteLine("1. Log a workout  2. View history  3. Personal bests  4. Exit");
    Console.Write("Choose: ");
    string choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            foreach (var pair in exercises)
                Console.WriteLine($"  {pair.Key}. {pair.Value.Name} ({pair.Value.Unit})");
            Console.Write("Exercise number: ");
            if (int.TryParse(Console.ReadLine(), out int num) && exercises.ContainsKey(num))
            {
                Exercise ex = exercises[num];
                Console.Write($"Result in {ex.Unit}: ");
                if (double.TryParse(Console.ReadLine(), out double result))
                {
                    log.Add(new WorkoutEntry(DateTime.Today, ex, result));
                    Console.WriteLine("Logged!");
                }
                else Console.WriteLine("Please enter a number.");
            }
            else Console.WriteLine("Invalid exercise.");
            break;

        case "2":
            foreach (WorkoutEntry e in log.GetAll()) Console.WriteLine(e);
            break;

        case "3":
            foreach (Exercise ex in exercises.Values)
            {
                WorkoutEntry best = log.GetPersonalBest(ex);
                Console.WriteLine(best == null
                    ? $"{ex.Name}: no workouts yet"
                    : $"{ex.Name}: {best.Result} {ex.Unit} on {best.Date:MM/dd}");
            }
            break;

        case "4":
            running = false;
            break;

        default:
            Console.WriteLine("Invalid choice.");
            break;
    }
}