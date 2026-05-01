using System.Text.Json;
using FitnessTracker;
using Spectre.Console;

// File paths
string libFile = "library.json";
string schedFile = "schedule.json";

List<Exercise> library = new List<Exercise>();
Dictionary<string, List<string>> schedule = new Dictionary<string, List<string>>();

// Load Data
if (File.Exists(libFile)) 
{
    string jsonContent = File.ReadAllText(libFile);
    library = JsonSerializer.Deserialize<List<Exercise>>(jsonContent) ?? new List<Exercise>();
}

if (File.Exists(schedFile)) 
{
    string jsonContent = File.ReadAllText(schedFile);
    schedule = JsonSerializer.Deserialize<Dictionary<string, List<string>>>(jsonContent) ?? new Dictionary<string, List<string>>();
}
while (true)
{
    AnsiConsole.Clear();
    // Simple, clean header instead of the big banner
    AnsiConsole.MarkupLine("[bold underline green]JAKE'S FITNESS TRACKER v1.0[/]");
    AnsiConsole.WriteLine();


    // MAIN MENU
    var choice = AnsiConsole.Prompt(
        new SelectionPrompt<string>()
            .Title("Select an option:")
            .PageSize(10)
            .AddChoices(new[] {
                "Add Exercises (F1)", "Delete Exercises (F1)", "View Full Library (F2)", 
                "Assign Exercises to Day (F3)", "View Today's Routine (F4)", "Exit"
            }));

    // F1: Add Exercises
    if (choice.StartsWith("Add"))
    {
        while (true)
        {
            var name = AnsiConsole.Ask<string>("[white]Exercise Name[/] (or type '[red]back[/]'):");
            if (name.ToLower() == "back") break;

            var cat = AnsiConsole.Ask<string>("[white]Category[/]:");
            var desc = AnsiConsole.Ask<string>("[white]Description[/]:");

            library.Add(new Exercise { Name = name, Category = cat, Description = desc });
            File.WriteAllText(libFile, JsonSerializer.Serialize(library));
            AnsiConsole.MarkupLine($"[green]✔[/] Added {name}!");
        }
    }

    // F1: Batch Delete
    else if (choice.StartsWith("Delete"))
    {
        if (library.Count == 0) { AnsiConsole.MarkupLine("[red]Library is empty![/]"); Thread.Sleep(1000); continue; }

        var toDelete = AnsiConsole.Prompt(
            new MultiSelectionPrompt<Exercise>()
                .Title("Select exercises to [red]DELETE[/] (Space to select, Enter to confirm)")
                .NotRequired()
                .InstructionsText("[grey](Type 'back' to cancel)[/]")
                .AddChoices(library));

        foreach (var ex in toDelete)
        {
            library.Remove(ex);
            foreach (var day in schedule.Keys) schedule[day].RemoveAll(name => name == ex.Name);
            AnsiConsole.MarkupLine($"[red]✖[/] Deleted {ex.Name}");
        }
        File.WriteAllText(libFile, JsonSerializer.Serialize(library));
        File.WriteAllText(schedFile, JsonSerializer.Serialize(schedule));
        AnsiConsole.MarkupLine("\n[grey]Press Enter to return...[/]"); Console.ReadLine();
    }

    // F2: View Library
    else if (choice.StartsWith("View Full"))
    {
        var table = new Table().Border(TableBorder.Rounded);
        table.AddColumn("[blue]Name[/]");
        table.AddColumn("[blue]Category[/]");
        table.AddColumn("[blue]Description[/]");

        foreach (var ex in library) table.AddRow(ex.Name, ex.Category, ex.Description);
        
        AnsiConsole.Write(table);
        AnsiConsole.MarkupLine("\n[grey]Press Enter to return...[/]");
        Console.ReadLine();
    }

    // F3: Assign to Day
    else if (choice.StartsWith("Assign"))
    {
        var day = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("Select [yellow]Day[/]:")
                .AddChoices(new[] { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday", "Main Menu" }));

        if (day == "Main Menu") continue;

        var selectedEx = AnsiConsole.Prompt(
            new MultiSelectionPrompt<string>()
                .Title($"Assign to [blue]{day}[/]")
                .InstructionsText("[grey](Space to select multiple, Enter to confirm)[/]")
                .AddChoices(library.Select(e => e.Name)));

        if (!schedule.ContainsKey(day)) schedule[day] = new List<string>();
        schedule[day].AddRange(selectedEx);
        
        File.WriteAllText(schedFile, JsonSerializer.Serialize(schedule));
        AnsiConsole.MarkupLine($"[green]✔[/] Updated {day}'s schedule!");
        Thread.Sleep(1000);
    }

    // F4: View Today
    else if (choice.StartsWith("View Today"))
    {
        string today = DateTime.Now.DayOfWeek.ToString();
        if (schedule.ContainsKey(today) && schedule[today].Count > 0)
        {
            var list = string.Join("\n", schedule[today].Select(ex => $"[green]•[/] {ex}"));
            AnsiConsole.Write(new Panel(list).Header($"Today's Routine").BorderColor(Color.Blue));
        }
        else
        {
            AnsiConsole.MarkupLine("[grey]Nothing planned for today. Enjoy a rest day![/]");
        }

        AnsiConsole.MarkupLine("\n[grey]Press Enter to return...[/]");
        Console.ReadLine();
    }

    else if (choice == "Exit") break;
}