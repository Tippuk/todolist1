using System.Text.Json.Serialization;

namespace todolist.Models;

public class TaskItem
{
    private string _name = string.Empty;
    private Priority _priority;
    private Category _category;
    private DateTime? _dueDate;
    private bool _isCompleted;
    private List<TaskItem> _subtasks = new();

    public string Name
    {
        get => _name;
        set => _name = value ?? string.Empty;
    }

    public Priority Priority
    {
        get => _priority;
        set => _priority = value;
    }

    public Category Category
    {
        get => _category;
        set => _category = value;
    }

    public DateTime? DueDate
    {
        get => _dueDate;
        set => _dueDate = value;
    }

    public bool IsCompleted
    {
        get => _isCompleted;
        set => _isCompleted = value;
    }

    [JsonPropertyName("subtasks")]
    public List<TaskItem> Subtasks
    {
        get => _subtasks;
        set => _subtasks = value ?? new List<TaskItem>();
    }

    public TaskItem() { }

    public TaskItem(string name, Priority priority, Category category, DateTime? dueDate, bool isCompleted = false)
    {
        _name = name;
        _priority = priority;
        _category = category;
        _dueDate = dueDate;
        _isCompleted = isCompleted;
    }

    /// <summary>
    /// Проверяет, что срок подзадачи не позже срока родительской задачи.
    /// </summary>
    public bool IsValidSubtaskDueDate(DateTime? subtaskDueDate, DateTime? parentDueDate)
    {
        if (parentDueDate == null) return true;
        if (subtaskDueDate == null) return true;
        return subtaskDueDate.Value.Date <= parentDueDate.Value.Date;
    }

    public TaskItem Clone()
    {
        var copy = new TaskItem(Name, Priority, Category, DueDate, IsCompleted);
        foreach (var st in Subtasks)
            copy.Subtasks.Add(st.Clone());
        return copy;
    }
}
