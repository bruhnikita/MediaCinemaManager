// Core/Repositories/ITagRepository.cs
using MediaCinemaManager.Database.Entities;

namespace MediaCinemaManager.Core.Repositories;

public interface ITagRepository
{
    Task<TagEntity> GetOrCreateTagAsync(string tagName);
}