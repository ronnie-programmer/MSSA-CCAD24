public class WorkoutEntry
{
    public DateTime Date { get; set; }
    public Exercise Exercise { get; set; }
    public double Result { get; set; }

    public WorkoutEntry(DateTime date, Exercise exercise, double result)
    {
        Date = date;
        Exercise = exercise;
        Result = result;
    }

    public override string ToString() =>
        $"{Date:MM/dd}  {Exercise.Name,-14} {Result} {Exercise.Unit}";
}
