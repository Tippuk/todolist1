using todolist.Models;
using todolist.Services;

namespace todolist;

public partial class MainForm : Form
{
    private readonly TodoListManager _manager;
    private readonly CategoryColorsService _categoryColors;
    private readonly NotificationService _notificationService;
    private readonly NotifyIcon _notifyIcon;
    private List<TaskItem> _displayedTasks = new();
    private Category? _filterCategory;
    private System.Windows.Forms.Timer? _notificationTimer;

    public MainForm()
    {
        _manager = new TodoListManager();
        _categoryColors = new CategoryColorsService();
        _notifyIcon = new NotifyIcon
        {
            Icon = SystemIcons.Application,
            Visible = true,
            Text = "Список задач"
        };
        _notificationService = new NotificationService(_notifyIcon);
        InitializeComponent();
        SetupFilterCombo();
        _manager.Load();
        _categoryColors.Load();
        RefreshTaskList();
        StartNotificationTimer();
    }

    private void SetupFilterCombo()
    {
        comboFilter.Items.Clear();
        comboFilter.Items.Add("Все категории");
        foreach (Category c in Enum.GetValues(typeof(Category)))
            comboFilter.Items.Add(c.ToString());
        comboFilter.SelectedIndex = 0;
    }

    private void StartNotificationTimer()
    {
        _notificationTimer = new System.Windows.Forms.Timer { Interval = 60_000 };
        _notificationTimer.Tick += (_, _) =>
        {
            _notificationService.CheckAndNotify(_manager.Tasks);
        };
        _notificationTimer.Start();
        _notificationService.CheckAndNotify(_manager.Tasks);
    }

    private void RefreshTaskList()
    {
        _displayedTasks = _manager.GetTasksFilteredByCategory(_filterCategory).ToList();
        gridTasks.Rows.Clear();
        foreach (var t in _displayedTasks)
        {
            var idx = gridTasks.Rows.Add(
                t.Name,
                t.Priority.ToString(),
                t.Category.ToString(),
                t.DueDate?.ToString("dd.MM.yyyy") ?? "—",
                t.IsCompleted ? "Да" : "Нет",
                t.Subtasks.Count.ToString());
            gridTasks.Rows[idx].Tag = t;
            gridTasks.Rows[idx].DefaultCellStyle.BackColor = _categoryColors.GetColor(t.Category);
        }
    }

    private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
    {
        _notificationTimer?.Stop();
        _notifyIcon.Visible = false;
        _notifyIcon.Dispose();
        _manager.Save();
        _categoryColors.Save();
    }

    private void btnAdd_Click(object sender, EventArgs e)
    {
        using var form = new TaskEditForm(null);
        if (form.ShowDialog() != DialogResult.OK) return;
        _manager.AddTask(form.Task);
        _manager.Sort(SortBy.DueDate);
        RefreshTaskList();
    }

    private void btnEdit_Click(object sender, EventArgs e)
    {
        var task = GetSelectedTask();
        if (task == null) return;
        using var form = new TaskEditForm(task);
        if (form.ShowDialog() != DialogResult.OK) return;
        task.Name = form.Task.Name;
        task.Priority = form.Task.Priority;
        task.Category = form.Task.Category;
        task.DueDate = form.Task.DueDate;
        task.IsCompleted = form.Task.IsCompleted;
        RefreshTaskList();
    }

    private void btnDelete_Click(object sender, EventArgs e)
    {
        var task = GetSelectedTask();
        if (task == null) return;
        if (MessageBox.Show($"Удалить задачу «{task.Name}»?", "Подтверждение", MessageBoxButtons.YesNo) != DialogResult.Yes)
            return;
        _manager.RemoveTask(task);
        RefreshTaskList();
    }

    private void btnMarkCompleted_Click(object sender, EventArgs e)
    {
        var task = GetSelectedTask();
        if (task == null) return;
        task.IsCompleted = !task.IsCompleted;
        RefreshTaskList();
    }

    private void btnSubtask_Click(object sender, EventArgs e)
    {
        var task = GetSelectedTask();
        if (task == null) return;
        using var form = new TaskEditForm(null, isSubtask: true, parentDueDate: task.DueDate);
        if (form.ShowDialog() != DialogResult.OK) return;
        var sub = form.Task;
        if (task.DueDate.HasValue && sub.DueDate > task.DueDate.Value.Date)
            sub.DueDate = task.DueDate.Value.Date;
        task.Subtasks.Add(sub);
        RefreshTaskList();
    }

    private void btnEditSubtask_Click(object sender, EventArgs e)
    {
        var (parent, sub) = GetSelectedSubtask();
        if (parent == null || sub == null) return;
        using var form = new TaskEditForm(sub, isSubtask: true, parentDueDate: parent.DueDate);
        if (form.ShowDialog() != DialogResult.OK) return;
        sub.Name = form.Task.Name;
        sub.Priority = form.Task.Priority;
        sub.Category = form.Task.Category;
        sub.DueDate = form.Task.DueDate;
        sub.IsCompleted = form.Task.IsCompleted;
        RefreshTaskList();
    }

    private void btnDeleteSubtask_Click(object sender, EventArgs e)
    {
        var (parent, sub) = GetSelectedSubtask();
        if (parent == null || sub == null) return;
        if (MessageBox.Show($"Удалить подзадачу «{sub.Name}»?", "Подтверждение", MessageBoxButtons.YesNo) != DialogResult.Yes)
            return;
        parent.Subtasks.Remove(sub);
        RefreshTaskList();
    }

    private void ApplySort(Services.SortBy sortBy)
    {
        _manager.Sort(sortBy);
        RefreshTaskList();
    }

    private void btnSortName_Click(object sender, EventArgs e) => ApplySort(Services.SortBy.Name);
    private void btnSortPriority_Click(object sender, EventArgs e) => ApplySort(Services.SortBy.Priority);
    private void btnSortCategory_Click(object sender, EventArgs e) => ApplySort(Services.SortBy.Category);
    private void btnSortDue_Click(object sender, EventArgs e) => ApplySort(Services.SortBy.DueDate);
    private void btnSortCompleted_Click(object sender, EventArgs e) => ApplySort(Services.SortBy.IsCompleted);

    private void comboFilter_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (comboFilter.SelectedIndex <= 0)
            _filterCategory = null;
        else
            _filterCategory = (Category)(comboFilter.SelectedIndex - 1);
        RefreshTaskList();
    }

    private void btnCategoryColors_Click(object sender, EventArgs e)
    {
        using var form = new CategoryColorsForm(_categoryColors);
        form.ShowDialog();
        RefreshTaskList();
    }

    private TaskItem? GetSelectedTask()
    {
        if (gridTasks.SelectedRows.Count == 0) return null;
        return gridTasks.SelectedRows[0].Tag as TaskItem;
    }

    private (TaskItem? parent, TaskItem? sub) GetSelectedSubtask()
    {
        var task = GetSelectedTask();
        if (task == null) return (null, null);
        if (listSubtasks.SelectedItems.Count == 0) return (task, null);
        var idx = listSubtasks.SelectedIndex;
        if (idx < 0 || idx >= task.Subtasks.Count) return (task, null);
        return (task, task.Subtasks[idx]);
    }

    private void gridTasks_SelectionChanged(object sender, EventArgs e)
    {
        listSubtasks.Items.Clear();
        var task = GetSelectedTask();
        if (task == null) return;
        foreach (var s in task.Subtasks)
            listSubtasks.Items.Add($"{s.Name} | {s.DueDate:dd.MM.yyyy} | {(s.IsCompleted ? "✓" : "")}");
    }
}
