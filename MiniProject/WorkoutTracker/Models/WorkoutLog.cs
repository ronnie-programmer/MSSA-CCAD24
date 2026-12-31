public class WorkoutLog
{
    private List<WorkoutEntry> entries = new List<WorkoutEntry>();

    public void Add(WorkoutEntry entry)
    {
        entries.Add(entry);
    }

    public List<WorkoutEntry> GetAll()
    {
        return entries;
    }

    public WorkoutEntry GetPersonalBest(Exercise exercise)
    {
        WorkoutEntry best = null;
        foreach (WorkoutEntry e in entries)
        {
            if (e.Exercise != exercise) continue;
            if (best == null) { best = e; continue; }

            bool better = exercise.LowerIsBetter ? e.Result < best.Result
                                                 : e.Result > best.Result;
            if (better) best = e;
        }
        return best;
    }
}