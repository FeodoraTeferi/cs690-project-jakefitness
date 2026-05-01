namespace FitnessTracker;

public class Exercise {
    public string Name { get; set; }
    public string Category { get; set; }
    public string Description { get; set; }

    public override string ToString() => $"[{Category.ToUpper()}] {Name} - {Description}";
}