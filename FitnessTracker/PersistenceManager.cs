using Newtonsoft.Json;

namespace FitnessTracker;

public class PersistenceManager
{
    private readonly string _filePath = "library.json";

    // This handles the "Save" logic we used to have in Program.cs
    public void Save(List<Exercise> exercises)
    {
        var json = JsonConvert.SerializeObject(exercises, Formatting.Indented);
        File.WriteAllText(_filePath, json);
    }

    // This handles the "Load" logic
    public List<Exercise> Load()
    {
        if (!File.Exists(_filePath)) return new List<Exercise>();
        
        var json = File.ReadAllText(_filePath);
        return JsonConvert.DeserializeObject<List<Exercise>>(json) ?? new List<Exercise>();
    }
}