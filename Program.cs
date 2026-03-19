using System.Text.Json;

// ─────────────────────────────────────────────
//  MODEL
// ─────────────────────────────────────────────

/// <summary>
/// Represents a single work item loaded from JSON.
/// Each property maps 1-to-1 with a JSON field.
/// </summary>
class WorkItem
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Type { get; set; } = "";       // Bug | Task | Feature
    public string Priority { get; set; } = "";   // High | Medium | Low
    public string Status { get; set; } = "";
    public string Assignee { get; set; } = "";
}

/// <summary>
/// Wrapper that matches the top-level JSON structure:
/// { "workItems": [ ... ] }
/// </summary>
class ProjectData
{
    public List<WorkItem> WorkItems { get; set; } = new();
}

// ─────────────────────────────────────────────
//  ENTRY POINT
// ─────────────────────────────────────────────

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        // ── Step 1: Read the JSON file ────────────────────────────────────
        string filePath = Path.Combine("data", "projects.json");

        if (!File.Exists(filePath))
        {
            Console.WriteLine($"ERROR: Could not find '{filePath}'.");
            Console.WriteLine("Make sure 'projects.json' is inside a 'data' folder.");
            return;
        }

        string jsonText = File.ReadAllText(filePath);   // reads the whole file as a string

        // ── Step 2: Deserialise JSON → C# objects ────────────────────────
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        ProjectData? data = JsonSerializer.Deserialize<ProjectData>(jsonText, options);

        if (data == null || data.WorkItems.Count == 0)
        {
            Console.WriteLine("No work items found in the JSON file.");
            return;
        }

        // Grab the list so it's easy to work with
        List<WorkItem> items = data.WorkItems;

        PrintHeader("PROJECT TRACKER — WORK ITEM REPORT");
        Console.WriteLine($"  Total items loaded: {items.Count}\n");

        // ════════════════════════════════════════════════════════════════
        //  SECTION A — Items grouped by Type
        // ════════════════════════════════════════════════════════════════
        PrintHeader("SECTION A: All Items Grouped by Type");

        var groupedByType = items
            .GroupBy(item => item.Type)
            .OrderBy(group => group.Key);

        foreach (var group in groupedByType)
        {
            Console.WriteLine($"\n  [{group.Key.ToUpper()}]  ({group.Count()} items)");
            Console.WriteLine(new string('─', 55));

            var sortedGroup = group.OrderBy(i => PriorityOrder(i.Priority));

            foreach (WorkItem item in sortedGroup)
            {
                Console.WriteLine($"  #{item.Id,-3} {item.Title,-38} | {item.Priority,-6} | {item.Status}");
            }
        }

        // ════════════════════════════════════════════════════════════════
        //  SECTION B — Only HIGH priority items
        // ════════════════════════════════════════════════════════════════
        PrintHeader("\nSECTION B: High-Priority Items Only");

        IEnumerable<WorkItem> highPriorityItems = items
            .Where(item => item.Priority == "High")
            .OrderBy(item => item.Type);

        Console.WriteLine($"\n  Found {highPriorityItems.Count()} High-priority items:\n");
        Console.WriteLine($"  {"#",-4} {"Title",-38} {"Type",-9} {"Assignee",-10} Status");
        Console.WriteLine(new string('─', 75));

        foreach (WorkItem item in highPriorityItems)
        {
            Console.WriteLine(
                $"  #{item.Id,-3} {item.Title,-38} {item.Type,-9} {item.Assignee,-10} {item.Status}");
        }

        // ════════════════════════════════════════════════════════════════
        //  SECTION C — Summary stats
        // ════════════════════════════════════════════════════════════════
        PrintHeader("\nSECTION C: Summary Statistics");

        IEnumerable<string> allTypes = items.Select(i => i.Type).Distinct().OrderBy(t => t);

        Console.WriteLine("\n  Work-item breakdown by type:");
        foreach (string type in allTypes)
        {
            int count = items.Count(i => i.Type == type);
            Console.WriteLine($"    {type,-12}: {count}");
        }

        Console.WriteLine("\n  Priority breakdown:");
        foreach (string priority in new[] { "High", "Medium", "Low" })
        {
            int count = items.Count(i => i.Priority == priority);
            Console.WriteLine($"    {priority,-12}: {count}");
        }

        Console.WriteLine("\n  Open items per assignee (only Open/In Progress):");
        var openPerAssignee = items
            .Where(i => i.Status == "Open" || i.Status == "In Progress")
            .GroupBy(i => i.Assignee)
            .OrderBy(g => g.Key);

        foreach (var g in openPerAssignee)
            Console.WriteLine($"    {g.Key,-12}: {g.Count()} open");

        Console.WriteLine("\n  Done! Press any key to exit.");
        Console.ReadKey();
    }

    // ─────────────────────────────────────────────
    //  HELPER METHODS
    // ─────────────────────────────────────────────

    static int PriorityOrder(string priority) => priority switch
    {
        "High"   => 1,
        "Medium" => 2,
        "Low"    => 3,
        _        => 99
    };

    static void PrintHeader(string title)
    {
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine($"  ╔══ {title} ");
        Console.ResetColor();
    }
}