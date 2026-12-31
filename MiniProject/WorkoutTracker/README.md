# BMT Workout Tracker

## Project Overview
A C# console app that helps someone preparing for Basic Military Training (BMT) log workouts, view history, and see personal bests.

## Problem Statement
BMT fitness tests focus on a few exercises (push-ups, sit-ups, 1.5-mile run, plank). It's easy to lose track of progress without a simple log.

## Target Audience
Recruits and trainees preparing for BMT fitness tests.

## Functional Requirements
- Log a workout (exercise + result)
- View workout history
- Show personal best per exercise (lower time is better for the run)

## Technology Stack
C# / .NET 10 console app, built in VS Code on macOS.

## Solution Architecture
- `Models/Exercise.cs`: an exercise and its unit (reps/minutes)
- `Models/WorkoutEntry.cs`: one result on one date
- `Models/WorkoutLog.cs`: stores entries, finds personal bests
- `Program.cs`: console menu

## Data Structures
- `Dictionary<int, Exercise>`: exercises looked up by menu number (O(1))
- `List<WorkoutEntry>`: logged workouts

## Algorithms and Complexity
Personal best = linear scan of the log, O(n).

## Data Persistence
Hard-coded sample data only; nothing is saved between runs.

## Exception Handling
`TryParse` rejects non-numeric input instead of crashing.

## How to Run
cd WorkoutTracker
dotnet run

## Known Limitations
No saving to a file or database; single user.

## Future Enhancements
Save to a JSON file, weekly summaries, goal tracking toward BMT standards, a GUI (MAUI).