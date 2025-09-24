// WPF/ViewModels/MainViewModel.cs
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MediaCinemaManager.Core.FileWatching;
using MediaCinemaManager.Core.Services;
using MediaCinemaManager.Infrastructure.Interfaces;
using MediaCinemaManager.Shared.Enums;
using MediaCinemaManager.Shared.Interfaces;
using MediaCinemaManager.Shared.Models;
using MediaCinemaManager.Shared.Models.Base;
using MediaCinemaManager.WPF.ViewModels;
using MediaCinemaManager.WPF.Views;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.ObjectModel;
using System.IO;
using System.Windows.Media.Imaging;

namespace MediaCinemaManager.WPF.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly IMediaService _mediaService;
    private readonly IFileWatcherService _fileWatcherService;
    private readonly SettingsService _settingsService;
    private readonly IServiceProvider _serviceProvider;

    [ObservableProperty] private string _searchQuery = string.Empty;
    [ObservableProperty] private ViewMode _currentViewMode;

    public ObservableCollection<MediaItemViewModel> MediaItems { get; } = new();

    public MainViewModel(
        IMediaService mediaService,
        IFileWatcherService fileWatcherService,
        SettingsService settingsService,
        IServiceProvider serviceProvider)
    {
        _mediaService = mediaService;
        _fileWatcherService = fileWatcherService;
        _settingsService = settingsService;
        _serviceProvider = serviceProvider;

        var settings = _settingsService.Load();
        CurrentViewMode = settings.DefaultViewMode;

        LoadDataAsync();
        _fileWatcherService.StartWatchingAll(settings.WatchedDirectories);
    }

    private async Task LoadDataAsync()
    {
        var items = await _mediaService.GetAllAsync();
        await UpdateMediaItemsAsync(items);
    }

    [RelayCommand]
    private async Task Search()
    {
        var items = string.IsNullOrWhiteSpace(SearchQuery)
            ? await _mediaService.GetAllAsync()
            : await _mediaService.SearchAsync(SearchQuery);

        await UpdateMediaItemsAsync(items);
    }

    private async Task UpdateMediaItemsAsync(IEnumerable<MediaItemBase> items)
    {
        MediaItems.Clear();
        foreach (var item in items)
        {
            var vm = new MediaItemViewModel(_mediaService)
            {
                Id = item.Id,
                Name = item.Name,
                FilePath = item.FilePath,
                SizeBytes = item.SizeBytes,
                DateModified = item.DateModified,
                Description = item.Description,
                Preview = item.Preview != null ? BytesToImage(item.Preview) : null,
                TypeDisplay = item.Type.ToString(),
                Tags = item.Tags.ToList()
            };

            switch (item)
            {
                case Shared.Models.Video video:
                    vm.SpecificInfo = $"{video.Duration?.ToString(@"hh\:mm\:ss") ?? "—"} | {video.Resolution ?? "—"}";
                    break;
                case Shared.Models.Audio audio:
                    vm.SpecificInfo = $"{audio.Duration?.ToString(@"mm\:ss") ?? "—"} | {audio.Artist ?? "—"}";
                    break;
                case Shared.Models.Photo photo:
                    vm.SpecificInfo = $"{photo.Width}x{photo.Height}";
                    break;
                case Shared.Models.ApplicationItem app:
                    vm.SpecificInfo = app.Version ?? "—";
                    break;
            }

            MediaItems.Add(vm);
        }
    }

    private BitmapImage? BytesToImage(byte[]? data)
    {
        if (data == null) return null;

        try
        {
            using var stream = new MemoryStream(data);
            var image = new BitmapImage();
            image.BeginInit();
            image.CacheOption = BitmapCacheOption.OnLoad;
            image.StreamSource = stream;
            image.EndInit();
            image.Freeze();
            return image;
        }
        catch
        {
            return null;
        }
    }

    [RelayCommand]
    private void SwitchToGrid() => CurrentViewMode = ViewMode.Grid;

    [RelayCommand]
    private void SwitchToList() => CurrentViewMode = ViewMode.List;

    [RelayCommand]
    private void OpenSettings()
    {
        var settingsVm = new SettingsViewModel(_settingsService, () =>
        {
            var newSettings = _settingsService.Load();
            _fileWatcherService.StopAll();
            _fileWatcherService.StartWatchingAll(newSettings.WatchedDirectories);
        });

        var settingsWindow = new SettingsWindow(settingsVm);
        settingsWindow.ShowDialog();
    }
}