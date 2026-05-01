namespace FitnessTracker;

public class WorkoutManager
{
    public List<Exercise> Exercises { get; set; } = new();

    // FR6: Mark exercise as complete
    public void MarkAsComplete(string exerciseName)
    {
        var exercise = Exercises.FirstOrDefault(e => e.Name.Equals(exerciseName, StringComparison.OrdinalIgnoreCase));
        if (exercise != null) exercise.IsCompleted = true;
    }

    // FR7 & FR8: Generate Random Workout with optional Category Filter
    public List<Exercise> GetRandomWorkout(int count, string? category = null)
    {
        var pool = string.IsNullOrEmpty(category) 
            ? Exercises 
            : Exercises.Where(e => e.Category.Equals(category, StringComparison.OrdinalIgnoreCase)).ToList();

        return pool.OrderBy(x => Guid.NewGuid()).Take(count).ToList();
    }
}

public class Exercise
{
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public bool IsCompleted { get; set; } = false;
}