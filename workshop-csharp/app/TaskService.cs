using System.Globalization;
using System.Text.Json.Nodes;

namespace Workshop;

public static class TaskService
{
    public static List<JsonObject> LoadTasks(string filePath)
    {
        var data = JsonNode.Parse(File.ReadAllText(filePath))!.AsObject();
        return data["tasks"]!.AsArray().Select(task => task!.AsObject()).ToList();
    }

    public static List<JsonObject> FindOverdueTasks(List<JsonObject> tasks, DateOnly today)
    {
        var overdue = new List<JsonObject>();
        foreach (var task in tasks)
        {
            var due = DateOnly.ParseExact(task["due_date"]!.GetValue<string>(), "yyyy-MM-dd", CultureInfo.InvariantCulture);
            if (!(task["done"]?.GetValue<bool>() ?? false) && due < today)
            {
                overdue.Add(task);
            }
        }
        return overdue;
    }

    public static bool CompleteTask(List<JsonObject> tasks, int taskId)
    {
        foreach (var task in tasks)
        {
            if (task["id"]!.GetValue<int>() == taskId)
            {
                task["done"] = true;
                return true;
            }
        }
        return false;
    }

    public static Dictionary<string, int> CountOpenByOwner(List<JsonObject> tasks)
    {
        var counts = new Dictionary<string, int>();
        foreach (var task in tasks)
        {
            if (task["done"]?.GetValue<bool>() ?? false)
            {
                continue;
            }
            var owner = task["owner"]!.GetValue<string>();
            counts[owner] = counts.GetValueOrDefault(owner) + 1;
        }
        return counts;
    }
}
