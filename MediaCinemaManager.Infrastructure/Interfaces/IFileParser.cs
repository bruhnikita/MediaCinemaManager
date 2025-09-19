// Infrastructure/Interfaces/IFileParser.cs
using MediaCinemaManager.Shared.Models.Base;

namespace MediaCinemaManager.Infrastructure.Interfaces;

public interface IFileParser
{
    bool CanParse(string filePath);
    Task<MediaItemBase?> ParseAsync(string filePath);
}