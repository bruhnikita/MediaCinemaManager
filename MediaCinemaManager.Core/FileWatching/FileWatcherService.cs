// Infrastructure/FileWatching/FileWatcherService.cs
using MediaCinemaManager.Infrastructure.Interfaces;
using MediaCinemaManager.Shared.Interfaces;
using System.IO;
using System.Linq;
using System.Threading;

namespace MediaCinemaManager.Core.FileWatching;

public class FileWatcherService : IFileWatcherService
{
    private readonly List<string> _watchedDirectories = new();

    private readonly IMediaService _mediaService;
    private readonly Dictionary<string, FileSystemWatcher> _watchers = new();
    private readonly Dictionary<string, DateTime> _lastEventAt = new();
    private readonly TimeSpan _debounceWindow = TimeSpan.FromMilliseconds(500);
    private readonly Timer? _cleanupTimer;


    public FileWatcherService(IMediaService mediaService)
    {
        _mediaService = mediaService;
        
        // Периодическая очистка старых записей из словаря событий (каждые 10 минут)
        _cleanupTimer = new Timer(CleanupOldEvents, null, TimeSpan.FromMinutes(10), TimeSpan.FromMinutes(10));
    }

    public void StartWatchingAll(IEnumerable<string> directories)
    {
        foreach (var dir in directories)
        {
            StartWatching(dir);
        }
    }

    public void StartWatching(string directoryPath)
    {
        if (!Directory.Exists(directoryPath) || _watchers.ContainsKey(directoryPath))
            return;

        var watcher = new FileSystemWatcher(directoryPath)
        {
            IncludeSubdirectories = true,
            EnableRaisingEvents = true,
            NotifyFilter = NotifyFilters.FileName | NotifyFilters.LastWrite | NotifyFilters.Size
        };

        watcher.Created += async (s, e) => await HandleFileChange(e.FullPath);
        watcher.Changed += async (s, e) => await HandleFileChange(e.FullPath);
        watcher.Renamed += async (s, e) =>
        {
            await _mediaService.RemoveByPathAsync(e.OldFullPath);
            await HandleFileChange(e.FullPath);
        };
        watcher.Deleted += async (s, e) => await _mediaService.RemoveByPathAsync(e.FullPath);

        _watchers[directoryPath] = watcher;
        _watchedDirectories.Add(directoryPath);
    }

    public IReadOnlyList<string> GetWatchedDirectories() => _watchedDirectories;

    public void StopWatching(string directoryPath)
    {
        if (_watchers.TryGetValue(directoryPath, out var watcher))
        {
            watcher.EnableRaisingEvents = false;
            watcher.Dispose();
            _watchers.Remove(directoryPath);
            Console.WriteLine($"Наблюдение за папкой остановлено: {directoryPath}");
        }
    }

    public void StopAll()
    {
        foreach (var watcher in _watchers.Values)
        {
            watcher.EnableRaisingEvents = false;
            watcher.Dispose();
        }
        _watchers.Clear();
        _cleanupTimer?.Dispose();
        Console.WriteLine("Все наблюдатели остановлены.");
    }
    
    private void CleanupOldEvents(object? state)
    {
        try
        {
            var cutoff = DateTime.UtcNow - TimeSpan.FromHours(1);
            var keysToRemove = _lastEventAt
                .Where(kvp => kvp.Value < cutoff)
                .Select(kvp => kvp.Key)
                .ToList();
            
            foreach (var key in keysToRemove)
            {
                _lastEventAt.Remove(key);
            }
            
            if (keysToRemove.Count > 0)
            {
                System.Diagnostics.Debug.WriteLine($"Очищено {keysToRemove.Count} старых записей из кэша событий файлов");
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка при очистке старых событий: {ex.Message}");
        }
    }

    private async Task HandleFileChange(string filePath)
    {
        // Игнорируем временные файлы, скрытые файлы, системные
        if (IsIgnoredFile(filePath)) return;

        // Debounce: игнорируем события слишком часто по одному и тому же пути
        var now = DateTime.UtcNow;
        if (_lastEventAt.TryGetValue(filePath, out var last) && (now - last) < _debounceWindow)
        {
            return;
        }
        _lastEventAt[filePath] = now;

        try
        {
            // Ждём, пока файл не перестанет быть занятым (например, копируется)
            await WaitForFileReadyAsync(filePath);

            Console.WriteLine($"Обнаружено изменение: {filePath}");
            await _mediaService.UpsertFromFileAsync(filePath);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка при обработке файла {filePath}: {ex.Message}");
        }
    }

    private bool IsIgnoredFile(string filePath)
    {
        var fileName = Path.GetFileName(filePath);
        return fileName.StartsWith("~$") || // временные файлы Office
               fileName.StartsWith(".") ||   // скрытые файлы
               Path.GetExtension(filePath).Equals(".tmp", StringComparison.OrdinalIgnoreCase) ||
               Path.GetExtension(filePath).Equals(".part", StringComparison.OrdinalIgnoreCase);
    }

    private async Task WaitForFileReadyAsync(string filePath)
    {
        const int maxRetries = 10;
        const int delayMs = 500;

        for (int i = 0; i < maxRetries; i++)
        {
            try
            {
                using var stream = File.Open(filePath, FileMode.Open, FileAccess.Read, FileShare.None);
                return; // Файл готов
            }
            catch (IOException)
            {
                await Task.Delay(delayMs);
            }
        }

        throw new IOException($"Файл {filePath} не стал доступен для чтения после {maxRetries} попыток.");
    }
}