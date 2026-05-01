namespace FitnessTracker;

public class Exercise
{
    // Use the required keyword to satisfy null-safety checks
    public required string Name { get; set; }
    public required string Category { get; set; }
    public required string Description { get; set; }

    public override string ToString()
    {
        return $"[bold]{Name}[/] ({Category}) - {Description}";
    }
}