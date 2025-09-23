// Infrastructure/Interfaces/IFileWatcherService.cs
namespace MediaCinemaManager.Infrastructure.Interfaces;

public interface IFileWatcherService
{
    void StartWatching(string directoryPath);
    void StopWatching(string directoryPath);
    void StopAll();
}