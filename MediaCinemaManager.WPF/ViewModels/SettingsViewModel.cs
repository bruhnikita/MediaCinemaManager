// WPF/ViewModels/SettingsViewModel.cs
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MediaCinemaManager.Core.Services;
using MediaCinemaManager.Shared.Enums;
using MediaCinemaManager.Shared.Models;
using Microsoft.Win32;
using System.Collections.ObjectModel;

namespace MediaCinemaManager.WPF.ViewModels;

public partial class SettingsViewModel : ObservableObject
{
    private readonly SettingsService _settingsService;
    private readonly Action _onSettingsSaved;

    public ObservableCollection<string> WatchedDirectories { get; } = new();

    [ObservableProperty] private ViewMode _defaultViewMode;

    public SettingsViewModel(SettingsService settingsService, Action onSettingsSaved)
    {
        _settingsService = settingsService;
        _onSettingsSaved = onSettingsSaved;

        var settings = _settingsService.Load();
        DefaultViewMode = settings.DefaultViewMode;
        foreach (var dir in settings.WatchedDirectories)
            WatchedDirectories.Add(dir);
    }

    [RelayCommand]
    private void AddDirectory()
    {
        var dialog = new OpenFolderDialog();
        if (dialog.ShowDialog() == true)
        {
            if (!WatchedDirectories.Contains(dialog.FolderName))
                WatchedDirectories.Add(dialog.FolderName);
        }
    }

    [RelayCommand]
    private void RemoveDirectory(string directory)
    {
        WatchedDirectories.Remove(directory);
    }

    [RelayCommand]
    private void Save()
    {
        var settings = new AppSettings
        {
            WatchedDirectories = WatchedDirectories.ToList(),
            DefaultViewMode = DefaultViewMode
        };

        _settingsService.Save(settings);
        _onSettingsSaved?.Invoke();
    }
}