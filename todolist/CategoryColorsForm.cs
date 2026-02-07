using todolist.Models;
using todolist.Services;

namespace todolist;

public partial class CategoryColorsForm : Form
{
    private readonly CategoryColorsService _service;
    private readonly Dictionary<Category, Button> _colorButtons = new();

    public CategoryColorsForm(CategoryColorsService service)
    {
        _service = service;
        InitializeComponent();
        BuildCategoryRows();
    }

    private void BuildCategoryRows()
    {
        var y = 20;
        foreach (Category cat in Enum.GetValues(typeof(Category)))
        {
            var lbl = new Label
            {
                Text = cat.ToString(),
                Location = new Point(20, y),
                AutoSize = true
            };
            var btn = new Button
            {
                Location = new Point(120, y - 2),
                Size = new Size(120, 26),
                BackColor = _service.GetColor(cat),
                Text = "Изменить",
                Tag = cat
            };
            btn.Click += ColorButton_Click;
            _colorButtons[cat] = btn;
            panelMain.Controls.Add(lbl);
            panelMain.Controls.Add(btn);
            y += 35;
        }
    }

    private void ColorButton_Click(object? sender, EventArgs e)
    {
        if (sender is not Button btn || btn.Tag is not Category cat) return;
        using var dlg = new ColorDialog
        {
            Color = _service.GetColor(cat)
        };
        if (dlg.ShowDialog() != DialogResult.OK) return;
        _service.SetColor(cat, dlg.Color);
        btn.BackColor = dlg.Color;
    }

    private void btnClose_Click(object sender, EventArgs e)
    {
        Close();
    }
}
