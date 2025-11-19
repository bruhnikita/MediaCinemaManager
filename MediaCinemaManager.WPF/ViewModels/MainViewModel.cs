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
    private CancellationTokenSource _searchCancellationTokenSource = new();

    [ObservableProperty] private string _searchQuery = string.Empty;
    [ObservableProperty] private ViewMode _currentViewMode;

    public ObservableCollection<MediaItemViewModel> MediaItems { get; } = new();
    public ObservableCollection<string> AvailableTags { get; } = new();

    [ObservableProperty] private bool _filterVideos = true;
    [ObservableProperty] private bool _filterAudios = true;
    [ObservableProperty] private bool _filterPhotos = true;
    [ObservableProperty] private bool _filterApps = true;
    [ObservableProperty] private string _filterTagsText = string.Empty;
    [ObservableProperty] private SortField _sortBy = SortField.DateModified;
    [ObservableProperty] private bool _sortDesc = true;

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

        // Подписываемся на изменения фильтров для автоматического поиска
        PropertyChanged += async (s, e) =>
        {
            if (e.PropertyName == nameof(FilterVideos) ||
                e.PropertyName == nameof(FilterAudios) ||
                e.PropertyName == nameof(FilterPhotos) ||
                e.PropertyName == nameof(FilterApps) ||
                e.PropertyName == nameof(FilterTagsText) ||
                e.PropertyName == nameof(SortBy) ||
                e.PropertyName == nameof(SortDesc) ||
                e.PropertyName == nameof(SearchQuery))
            {
                // Используем debounce для избежания слишком частого поиска при быстром вводе
                await PerformSearchWithDebounce();
            }
        };

        // Инициализируем асинхронные операции
        InitializeAsync(settings);
    }

    private async void InitializeAsync(AppSettings settings)
    {
        await LoadDataAsync();
        _fileWatcherService.StartWatchingAll(settings.WatchedDirectories);
        await IndexExistingFilesAsync(settings.WatchedDirectories);
    }

    private async Task LoadDataAsync()
    {
        var items = await _mediaService.GetAllAsync();
        await UpdateMediaItemsAsync(items);
    }

    private async Task IndexExistingFilesAsync(IEnumerable<string> directories)
    {
        foreach (var dir in directories)
        {
            if (!Directory.Exists(dir)) continue;
            try
            {
                foreach (var file in Directory.EnumerateFiles(dir, "*", SearchOption.AllDirectories))
                {
                    try
                    {
                        await _mediaService.UpsertFromFileAsync(file);
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"Ошибка индексации файла {file}: {ex.Message}");
                        // Продолжаем обработку других файлов
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка доступа к папке {dir}: {ex.Message}");
                // Продолжаем обработку других папок
            }
        }

        await LoadDataAsync();
    }

    [RelayCommand]
    private async Task Search()
    {
        var filters = BuildFilters();
        var items = await _mediaService.SearchAsync(filters);
        await UpdateMediaItemsAsync(items);
    }

    private async Task PerformSearchWithDebounce()
    {
        // Отменяем предыдущий поиск если он еще выполняется
        _searchCancellationTokenSource?.Cancel();
        _searchCancellationTokenSource?.Dispose();
        _searchCancellationTokenSource = new CancellationTokenSource();

        try
        {
            // Ждем 300ms перед поиском, чтобы дать пользователю время на ввод
            await Task.Delay(300, _searchCancellationTokenSource.Token);
            
            // Выполняем поиск
            var filters = BuildFilters();
            var items = await _mediaService.SearchAsync(filters);
            await UpdateMediaItemsAsync(items);
        }
        catch (OperationCanceledException)
        {
            // Поиск был отменен - это нормально
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка поиска: {ex.Message}");
        }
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
                    vm.IsLaunchAvailable = true;
                    break;
                case Shared.Models.Audio audio:
                    vm.SpecificInfo = $"{audio.Duration?.ToString(@"mm\:ss") ?? "—"} | {audio.Artist ?? "—"}";
                    vm.IsLaunchAvailable = true;
                    break;
                case Shared.Models.Photo photo:
                    vm.SpecificInfo = $"{photo.Width}x{photo.Height}";
                    vm.IsLaunchAvailable = false;
                    vm.IsPhoto = true;
                    break;
                case Shared.Models.ApplicationItem app:
                    vm.SpecificInfo = app.Version ?? "—";
                    vm.IsLaunchAvailable = true;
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

    private SearchFilters BuildFilters()
    {
        // Парсим теги: разделяем по запятой, убираем пробелы, фильтруем пустые
        var tags = string.IsNullOrWhiteSpace(FilterTagsText)
            ? new List<string>()
            : FilterTagsText
                .Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(t => t.Trim())
                .Where(t => !string.IsNullOrWhiteSpace(t))
                .ToList();

        return new SearchFilters
        {
            Query = string.IsNullOrWhiteSpace(SearchQuery) ? null : SearchQuery,
            IncludeVideos = FilterVideos,
            IncludeAudios = FilterAudios,
            IncludePhotos = FilterPhotos,
            IncludeApplications = FilterApps,
            Tags = tags,
            SortBy = SortBy,
            SortDesc = SortDesc
        };
    }

    [RelayCommand]
    private void SwitchToGrid() => CurrentViewMode = ViewMode.Grid;

    [RelayCommand]
    private void SwitchToList() => CurrentViewMode = ViewMode.List;

    [RelayCommand]
    private async Task ResetFilters()
    {
        SearchQuery = string.Empty;
        FilterVideos = true;
        FilterAudios = true;
        FilterPhotos = true;
        FilterApps = true;
        FilterTagsText = string.Empty;
        SortBy = SortField.DateModified;
        SortDesc = true;

        await LoadDataAsync();
    }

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