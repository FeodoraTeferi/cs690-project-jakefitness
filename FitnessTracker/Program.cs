using FitnessTracker;
using Spectre.Console;
using System.Text.Json;
using System.Linq;

// Initialize modules
var persistence = new PersistenceManager();
var workoutManager = new WorkoutManager();

// File paths
string schedFile = "schedule.json";

// Load existing data into the manager
workoutManager.Exercises = persistence.Load();

var schedule = File.Exists(schedFile) 
    ? JsonSerializer.Deserialize<Dictionary<string, List<string>>>(File.ReadAllText(schedFile)) ?? new() 
    : new Dictionary<string, List<string>>();

// Load existing data into the manager
workoutManager.Exercises = persistence.Load();

while (true)
{
    AnsiConsole.Clear();
    AnsiConsole.MarkupLine("[bold underline green]JAKE'S FITNESS TRACKER v2.0.0[/]");
    AnsiConsole.WriteLine();

    var choice = AnsiConsole.Prompt(
        new SelectionPrompt<string>()
            .Title("Select an option:")
            .PageSize(10)
            .AddChoices(new[] {
                "View Today's Routine",
                "Mark Exercise as Complete", // FR6
                "Add/Delete Exercises",
                "View Full Library",
                "Edit/Clear Daily Routine", // FR4
                "Surprise Workout", // FR7
                "Filtered Surprise Workout", // FR8
                "Exit"
            }));

    if (choice == "View Full Library")
    {
        var table = new Table().Border(TableBorder.Rounded);
        table.AddColumn("Name");
        table.AddColumn("Category");
        table.AddColumn("Target (Description)");
        table.AddColumn("Completed?");

        foreach (var ex in workoutManager.Exercises)
        {
            var status = ex.IsCompleted ? "[green]Yes[/]" : "[red]No[/]";
            table.AddRow(ex.Name, ex.Category, ex.Description, status);
        }
        AnsiConsole.Write(table);
        AnsiConsole.MarkupLine("\n[grey]Press Enter to return...[/]");
        Console.ReadLine();
    }

    else if (choice == "View Today's Routine")
    {
        string today = DateTime.Now.DayOfWeek.ToString();
        if (schedule.ContainsKey(today) && schedule[today].Count > 0)
        {
            var table = new Table().Border(TableBorder.Rounded);
            table.AddColumn("[yellow]Exercise[/]");
            table.AddColumn("[yellow]Status[/]");

            foreach (var name in schedule[today])
            {
                var ex = workoutManager.Exercises.FirstOrDefault(e => e.Name == name);
                var status = (ex != null && ex.IsCompleted) ? "[green]DONE[/]" : "[red]TO DO[/]";
                table.AddRow(name, status);
            }
            AnsiConsole.Write(new Panel(table).Header($"Today's Plan ({today})").BorderColor(Color.Blue));
        }
        else
        {
            AnsiConsole.MarkupLine("[grey]No exercises scheduled for today. Hit the surprise workout or rest![/]");
        }
        AnsiConsole.MarkupLine("\n[grey]Press Enter to return...[/]");
        Console.ReadLine();
    }

    // FR6: Mark as Complete
    else if (choice == "Mark Exercise as Complete")
    {
        var incomplete = workoutManager.Exercises.Where(e => !e.IsCompleted).ToList();
        if (!incomplete.Any()) { AnsiConsole.MarkupLine("[yellow]Everything is finished![/]"); Thread.Sleep(1000); continue; }

        var selected = AnsiConsole.Prompt(
            new SelectionPrompt<Exercise>()
                .Title("Which one did you crush today?")
                .AddChoices(incomplete));

        workoutManager.MarkAsComplete(selected.Name);
        persistence.Save(workoutManager.Exercises); // Save changes
        AnsiConsole.MarkupLine($"[green]✔[/] Awesome job on {selected.Name}!");
        Thread.Sleep(1000);
    }

    else if (choice == "Add/Delete Exercises")
    {
        var subChoice = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .AddChoices(new[] { "Add New Exercise", "Delete Exercises", "Back" }));

        if (subChoice == "Add New Exercise")
        {
            var name = AnsiConsole.Ask<string>("[white]Exercise Name[/]:");
            var cat = AnsiConsole.Ask<string>("[white]Category[/]:");
            var desc = AnsiConsole.Ask<string>("[white]Description (Target Body Part)[/]:");

            workoutManager.Exercises.Add(new Exercise { Name = name, Category = cat, Description = desc });
            persistence.Save(workoutManager.Exercises);
            AnsiConsole.MarkupLine($"[green]✔[/] Added {name}!");
        }
        else if (subChoice == "Delete Exercises")
        {
            var toDelete = AnsiConsole.Prompt(
                new MultiSelectionPrompt<Exercise>()
                    .Title("Select exercises to [red]DELETE[/]")
                    .AddChoices(workoutManager.Exercises));

            foreach (var ex in toDelete) workoutManager.Exercises.Remove(ex);
            persistence.Save(workoutManager.Exercises);
            AnsiConsole.MarkupLine("[red]✖[/] Deleted selected exercises.");
        }
        Thread.Sleep(1000);
    }

    // FR7 & FR8: Random Generation
    else if (choice.Contains("Surprise Workout"))
    {
        string? category = choice.Contains("Filtered") 
            ? AnsiConsole.Ask<string>("Enter category (e.g., Strength, Cardio):") 
            : null;

        var workout = workoutManager.GetRandomWorkout(3, category);
        
        if (!workout.Any()) { AnsiConsole.MarkupLine("[red]No exercises found matching that criteria.[/]"); }
        else 
        {
            AnsiConsole.MarkupLine($"[bold blue]Your Random {category} Workout:[/]");
            foreach (var ex in workout) AnsiConsole.MarkupLine($"- {ex.Name}");
        }
        AnsiConsole.MarkupLine("\n[grey]Press Enter to return...[/]");
        Console.ReadLine();
    }

    // FR4: Edit/Clear Routine
    else if (choice == "Edit/Clear Daily Routine")
    {
        var action = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .AddChoices(new[] { "Assign/Add to Day", "Delete from Specific Day", "Clear All Progress", "Back" }));
            
        if (action == "Assign/Add to Day")
        {
            var day = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("Select [yellow]Day[/]:")
                    .AddChoices(new[] { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday" }));

            var selectedEx = AnsiConsole.Prompt(
                new MultiSelectionPrompt<string>()
                    .Title($"Assign exercises to [blue]{day}[/]")
                    .AddChoices(workoutManager.Exercises.Select(e => e.Name)));

            if (!schedule.ContainsKey(day)) schedule[day] = new List<string>();
            schedule[day].AddRange(selectedEx);
            
            File.WriteAllText(schedFile, JsonSerializer.Serialize(schedule));
            AnsiConsole.MarkupLine($"[green]✔[/] Updated {day}'s schedule!");
        }
        else if (action == "Delete from Specific Day")
        {
            var day = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("Which [yellow]Day[/] do you want to edit?")
                    .AddChoices(schedule.Keys.Any() ? schedule.Keys.ToArray() : new[] { "Back" }));

            if (day != "Back" && schedule.ContainsKey(day))
            {
                var toRemove = AnsiConsole.Prompt(
                    new MultiSelectionPrompt<string>()
                        .Title($"Select exercises to [red]REMOVE[/] from {day}")
                        .AddChoices(schedule[day]));

                foreach (var name in toRemove) schedule[day].Remove(name);
                
                File.WriteAllText(schedFile, JsonSerializer.Serialize(schedule));
                AnsiConsole.MarkupLine($"[red]✖[/] Removed {toRemove.Count} exercises from {day}!");
            }
        }
        else if (action == "Clear All Progress")
        {
            foreach (var ex in workoutManager.Exercises) ex.IsCompleted = false;
            persistence.Save(workoutManager.Exercises);
            AnsiConsole.MarkupLine("[red]Progress reset for all exercises![/]");
        }
        Thread.Sleep(1000);
    }

    else if (choice == "Exit") break;
}