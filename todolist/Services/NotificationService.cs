using todolist.Models;

namespace todolist.Services;

public class NotificationService
{
    private readonly HashSet<string> _shown = new();
    private readonly NotifyIcon _notifyIcon;

    public NotificationService(NotifyIcon notifyIcon)
    {
        _notifyIcon = notifyIcon;
    }

    /// <summary>
    /// Проверяет задачи и показывает уведомления для тех, чей срок приближается (сегодня или завтра).
    /// </summary>
    public void CheckAndNotify(IEnumerable<TaskItem> tasks)
    {
        var today = DateTime.Today;
        var tomorrow = today.AddDays(1);

        foreach (var task in tasks)
        {
            if (task.IsCompleted || task.DueDate == null) continue;
            var d = task.DueDate.Value.Date;
            if (d != today && d != tomorrow) continue;

            var key = $"{task.Name}_{d:yyyyMMdd}";
            if (_shown.Contains(key)) continue;
            _shown.Add(key);

            var daysLeft = (d - today).Days;
            var title = daysLeft == 0 ? "Срок сегодня!" : "Срок завтра!";
            var body = $"{task.Name} — {task.DueDate:dd.MM.yyyy}";

            try
            {
                _notifyIcon.ShowBalloonTip(5000, title, body, ToolTipIcon.Info);
            }
            catch { }
        }

        foreach (var task in tasks)
        {
            foreach (var sub in task.Subtasks)
            {
                if (sub.IsCompleted || sub.DueDate == null) continue;
                var d = sub.DueDate.Value.Date;
                if (d != today && d != tomorrow) continue;
                var key = $"sub_{task.Name}_{sub.Name}_{d:yyyyMMdd}";
                if (_shown.Contains(key)) continue;
                _shown.Add(key);
                var subDaysLeft = (d - today).Days;
                var subTitle = subDaysLeft == 0 ? "Срок подзадачи сегодня!" : "Срок подзадачи завтра!";
                var subBody = $"{task.Name} → {sub.Name} — {sub.DueDate:dd.MM.yyyy}";
                try
                {
                    _notifyIcon.ShowBalloonTip(5000, subTitle, subBody, ToolTipIcon.Info);
                }
                catch { }
            }
        }
    }
}
