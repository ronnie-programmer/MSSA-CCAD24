public class Exercise
{
    public string Name { get; set; }
    public string Unit { get; set; }            // "reps" or "minutes"
    public bool LowerIsBetter { get; set; }     // true for the run (faster = better)

    public Exercise(string name, string unit, bool lowerIsBetter)
    {
        Name = name;
        Unit = unit;
        LowerIsBetter = lowerIsBetter;
    }
}
