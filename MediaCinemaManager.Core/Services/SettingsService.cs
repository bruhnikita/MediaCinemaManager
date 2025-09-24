// Core/Services/SettingsService.cs
using MediaCinemaManager.Shared.Models;

namespace MediaCinemaManager.Core.Services;

public class SettingsService
{
    private const string SettingsFileName = "settings.json";
    private readonly string _settingsPath;

    public SettingsService()
    {
        _settingsPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, SettingsFileName);
    }

    public AppSettings Load()
    {
        return AppSettings.Load(_settingsPath);
    }

    public void Save(AppSettings settings)
    {
        settings.Save(_settingsPath);
    }
}