using System.Text.Json;
using todolist.Models;

namespace todolist.Services;

public class CategoryColorsService
{
    private readonly Dictionary<Category, Color> _colors = new();
    private readonly string _filePath;

    public CategoryColorsService()
    {
        var appData = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "TodoList");
        Directory.CreateDirectory(appData);
        _filePath = Path.Combine(appData, "category_colors.json");
        SetDefaults();
        Load();
    }

    private void SetDefaults()
    {
        _colors[Category.Work] = Color.LightBlue;
        _colors[Category.Personal] = Color.LightGreen;
        _colors[Category.Study] = Color.LightYellow;
        _colors[Category.Shopping] = Color.LightCoral;
        _colors[Category.Health] = Color.LightPink;
        _colors[Category.Other] = Color.LightGray;
    }

    public Color GetColor(Category category)
    {
        return _colors.TryGetValue(category, out var c) ? c : Color.LightGray;
    }

    public void SetColor(Category category, Color color)
    {
        _colors[category] = color;
    }

    public void Load()
    {
        try
        {
            if (!File.Exists(_filePath)) return;
            var json = File.ReadAllText(_filePath);
            var dict = JsonSerializer.Deserialize<Dictionary<string, int>>(json);
            if (dict == null) return;
            foreach (var (key, value) in dict)
                if (Enum.TryParse<Category>(key, out var cat))
                    _colors[cat] = Color.FromArgb(value);
        }
        catch
        {
            // keep defaults
        }
    }

    public void Save()
    {
        try
        {
            var dict = _colors.ToDictionary(k => k.Key.ToString(), v => v.Value.ToArgb());
            var json = JsonSerializer.Serialize(dict);
            File.WriteAllText(_filePath, json);
        }
        catch { }
    }
}
