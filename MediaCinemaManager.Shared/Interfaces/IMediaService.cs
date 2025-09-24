using MediaCinemaManager.Shared.Models.Base;

namespace MediaCinemaManager.Shared.Interfaces;

public interface IMediaService
{
    Task<List<MediaItemBase>> GetAllAsync();
    Task<List<MediaItemBase>> SearchAsync(string query);
    Task UpsertFromFileAsync(string filePath);
    Task RemoveByPathAsync(string filePath);

    Task UpdateMetadataAsync(int id, string? description, List<string> tags);
}