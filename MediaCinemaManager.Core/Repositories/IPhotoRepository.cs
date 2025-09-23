// Core/Repositories/IPhotoRepository.cs
using MediaCinemaManager.Database.Entities;

namespace MediaCinemaManager.Core.Repositories;

public interface IPhotoRepository
{
    Task<PhotoEntity?> GetByFilePathAsync(string filePath);
    Task AddAsync(PhotoEntity photo);
    Task UpdateAsync(PhotoEntity photo);
    Task RemoveAsync(PhotoEntity photo);
    Task<List<PhotoEntity>> GetAllAsync();
    Task<List<PhotoEntity>> SearchAsync(string query);
}