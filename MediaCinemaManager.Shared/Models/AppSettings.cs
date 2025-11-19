// Shared/Models/AppSettings.cs
using MediaCinemaManager.Shared.Enums;
using System.Text.Json;

namespace MediaCinemaManager.Shared.Models;

public class AppSettings
{
    public List<string> WatchedDirectories { get; set; } = new();

    public ViewMode DefaultViewMode { get; set; } = ViewMode.Grid;

    /// <summary>
    /// Тип базы данных: "Local" (SQLite), "Server" (SQL Server) или "PostgreSQL"
    /// </summary>
    public string DatabaseType { get; set; } = "Local";

    /// <summary>
    /// Для локальной БД: путь к файлу. Для серверной: строка подключения
    /// </summary>
    public string? DatabaseConnection { get; set; }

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