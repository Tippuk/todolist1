using System.Text.Json;
using todolist.Models;

namespace todolist.Services;

public enum SortBy
{
    Name,
    Priority,
    Category,
    DueDate,
    IsCompleted
}

public class TodoListManager
{
    private List<TaskItem> _tasks = new();
    private readonly string _filePath;
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    public IReadOnlyList<TaskItem> Tasks => _tasks.AsReadOnly();

    public TodoListManager()
    {
        var appData = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "TodoList");
        Directory.CreateDirectory(appData);
        _filePath = Path.Combine(appData, "tasks.json");
    }

    public void Load()
    {
        try
        {
            if (!File.Exists(_filePath)) return;
            var json = File.ReadAllText(_filePath);
            var list = JsonSerializer.Deserialize<List<TaskItem>>(json, JsonOptions);
            _tasks = list ?? new List<TaskItem>();
        }
        catch
        {
            _tasks = new List<TaskItem>();
        }
    }

    public void Save()
    {
        try
        {
            var json = JsonSerializer.Serialize(_tasks, JsonOptions);
            File.WriteAllText(_filePath, json);
        }
        catch
        {
            // ignore save errors
        }
    }

    public void AddTask(TaskItem task)
    {
        _tasks.Add(task);
    }

    public void RemoveTask(TaskItem task)
    {
        _tasks.Remove(task);
    }

    public void RemoveTaskAt(int index)
    {
        if (index >= 0 && index < _tasks.Count)
            _tasks.RemoveAt(index);
    }

    public TaskItem? GetTaskAt(int index)
    {
        if (index < 0 || index >= _tasks.Count) return null;
        return _tasks[index];
    }

    public void Sort(SortBy sortBy)
    {
        _tasks = sortBy switch
        {
            SortBy.Name => _tasks.OrderBy(t => t.Name, StringComparer.OrdinalIgnoreCase).ToList(),
            SortBy.Priority => _tasks.OrderByDescending(t => (int)t.Priority).ToList(),
            SortBy.Category => _tasks.OrderBy(t => t.Category.ToString()).ToList(),
            SortBy.DueDate => _tasks.OrderBy(t => t.DueDate ?? DateTime.MaxValue).ToList(),
            SortBy.IsCompleted => _tasks.OrderBy(t => t.IsCompleted).ToList(),
            _ => _tasks
        };
        foreach (var task in _tasks)
            SortSubtasks(task, sortBy);
    }

    private static void SortSubtasks(TaskItem task, SortBy sortBy)
    {
        if (task.Subtasks.Count == 0) return;
        task.Subtasks = sortBy switch
        {
            SortBy.Name => task.Subtasks.OrderBy(t => t.Name, StringComparer.OrdinalIgnoreCase).ToList(),
            SortBy.Priority => task.Subtasks.OrderByDescending(t => (int)t.Priority).ToList(),
            SortBy.Category => task.Subtasks.OrderBy(t => t.Category.ToString()).ToList(),
            SortBy.DueDate => task.Subtasks.OrderBy(t => t.DueDate ?? DateTime.MaxValue).ToList(),
            SortBy.IsCompleted => task.Subtasks.OrderBy(t => t.IsCompleted).ToList(),
            _ => task.Subtasks
        };
    }

    public IEnumerable<TaskItem> GetTasksFilteredByCategory(Category? category)
    {
        if (category == null) return _tasks;
        return _tasks.Where(t => t.Category == category);
    }
}
