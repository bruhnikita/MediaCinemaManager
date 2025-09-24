// Infrastructure/Interfaces/IFileWatcherService.cs
using System.Collections.Generic;

namespace MediaCinemaManager.Infrastructure.Interfaces;

public interface IFileWatcherService
{
    void StartWatching(string directoryPath);
    void StopWatching(string directoryPath);
    void StopAll();
    void StartWatchingAll(IEnumerable<string> directories);
}