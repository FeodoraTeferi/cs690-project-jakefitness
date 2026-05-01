namespace FitnessTracker;

public class Exercise
{
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public string Description { get; set; } = ""; // Added back to fix errors
    public bool IsCompleted { get; set; } = false;

    // This helps Spectre.Console display the name correctly in SelectionPrompts
    public override string ToString() => Name; 
}