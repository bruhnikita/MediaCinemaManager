using MediaCinemaManager.Shared.Models.Base;
using MediaCinemaManager.Shared.Models;

namespace MediaCinemaManager.Shared.Interfaces;

public interface IMediaService
{
    Task<List<MediaItemBase>> GetAllAsync();
    Task<List<MediaItemBase>> SearchAsync(string query);
    Task<List<MediaItemBase>> SearchAsync(SearchFilters filters);
    Task UpsertFromFileAsync(string filePath);
    Task RemoveByPathAsync(string filePath);

    Task UpdateMetadataAsync(int id, string? description, List<string> tags);
}