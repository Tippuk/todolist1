using todolist.Models;
using todolist.Services;

namespace todolist;

public partial class TaskEditForm : Form
{
    private readonly TaskItem _task;
    private readonly DateTime? _parentDueDate;
    private readonly bool _isSubtask;

    public TaskItem Task => _task;

    public TaskEditForm(TaskItem? task, bool isSubtask = false, DateTime? parentDueDate = null)
    {
        _isSubtask = isSubtask;
        _parentDueDate = parentDueDate;
        _task = task?.Clone() ?? new TaskItem();
        InitializeComponent();
        FillControls();
    }

    private void FillControls()
    {
        textName.Text = _task.Name;
        comboPriority.DataSource = Enum.GetValues(typeof(Priority));
        comboPriority.SelectedItem = _task.Priority;
        comboCategory.DataSource = Enum.GetValues(typeof(Category));
        comboCategory.SelectedItem = _task.Category;
        checkCompleted.Checked = _task.IsCompleted;
        if (_task.DueDate.HasValue)
            dateDue.Value = _task.DueDate.Value.Date;
        else
            dateDue.Value = DateTime.Today;

        if (_isSubtask && _parentDueDate.HasValue)
        {
            dateDue.MaxDate = _parentDueDate.Value.Date;
            labelDue.Text = $"Срок (не позже {_parentDueDate:dd.MM.yyyy}):";
        }
    }

    private void ApplyToTask()
    {
        _task.Name = textName.Text.Trim();
        if (string.IsNullOrEmpty(_task.Name)) _task.Name = "Без названия";
        _task.Priority = (Priority)comboPriority.SelectedItem!;
        _task.Category = (Category)comboCategory.SelectedItem!;
        _task.IsCompleted = checkCompleted.Checked;
        _task.DueDate = dateDue.Value.Date;

        if (_isSubtask && _parentDueDate.HasValue && _task.DueDate > _parentDueDate.Value.Date)
            _task.DueDate = _parentDueDate.Value.Date;
    }

    private void btnOk_Click(object sender, EventArgs e)
    {
        ApplyToTask();
        DialogResult = DialogResult.OK;
        Close();
    }

    private void btnCancel_Click(object sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }
}
