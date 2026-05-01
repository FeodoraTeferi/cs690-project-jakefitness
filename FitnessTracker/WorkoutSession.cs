namespace FitnessTracker;

public class WorkoutSession {
    public DateTime Date { get; set; } = DateTime.Now;
    public List<Exercise> Exercises { get; set; } = new List<Exercise>();
}