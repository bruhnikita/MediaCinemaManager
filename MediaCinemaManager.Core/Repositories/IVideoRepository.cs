// Core/Repositories/IVideoRepository.cs
using MediaCinemaManager.Database.Entities;
using MediaCinemaManager.Shared.Models;

namespace MediaCinemaManager.Core.Repositories;

public interface IVideoRepository
{
    Task<VideoEntity?> GetByFilePathAsync(string filePath);
    Task AddAsync(VideoEntity video);
    Task UpdateAsync(VideoEntity video);
    Task RemoveAsync(VideoEntity video);
    Task<List<VideoEntity>> GetAllAsync();
    Task<List<VideoEntity>> SearchAsync(string query);
}