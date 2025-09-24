// Shared/Models/AppSettings.cs
using MediaCinemaManager.Shared.Enums;
using System.Text.Json;

namespace MediaCinemaManager.Shared.Models;

public class AppSettings
{
    public List<string> WatchedDirectories { get; set; } = new();

    public ViewMode DefaultViewMode { get; set; } = ViewMode.Grid;

    public static AppSettings Load(string path)
    {
        if (!File.Exists(path)) return new AppSettings();

        var json = File.ReadAllText(path);
        return JsonSerializer.Deserialize<AppSettings>(json) ?? new AppSettings();
    }

    public void Save(string path)
    {
        var json = JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(path, json);
    }
}