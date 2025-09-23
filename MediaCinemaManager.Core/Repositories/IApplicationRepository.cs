// Core/Repositories/IApplicationRepository.cs
using MediaCinemaManager.Database.Entities;

namespace MediaCinemaManager.Core.Repositories;

public interface IApplicationRepository
{
    Task<ApplicationEntity?> GetByFilePathAsync(string filePath);
    Task AddAsync(ApplicationEntity application);
    Task UpdateAsync(ApplicationEntity application);
    Task RemoveAsync(ApplicationEntity application);
    Task<List<ApplicationEntity>> GetAllAsync();
    Task<List<ApplicationEntity>> SearchAsync(string query);
}