// Core/Repositories/PhotoRepository.cs
using MediaCinemaManager.Core.Repositories;
using MediaCinemaManager.Database.Context;
using MediaCinemaManager.Database.Entities;
using Microsoft.EntityFrameworkCore;

namespace MediaCinemaManager.Core.Repositories;

public class PhotoRepository : IPhotoRepository
{
    private readonly MediaDbContext _context;

    public PhotoRepository(MediaDbContext context)
    {
        _context = context;
    }

    public async Task<PhotoEntity?> GetByFilePathAsync(string filePath)
    {
        return await _context.Photos
            .Include(p => p.PhotoTags)
            .ThenInclude(pt => pt.Tag)
            .FirstOrDefaultAsync(p => p.FilePath == filePath);
    }

    public async Task AddAsync(PhotoEntity photo)
    {
        _context.Photos.Add(photo);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(PhotoEntity photo)
    {
        _context.Photos.Update(photo);
        await _context.SaveChangesAsync();
    }

    public async Task RemoveAsync(PhotoEntity photo)
    {
        _context.Photos.Remove(photo);
        await _context.SaveChangesAsync();
    }

    public async Task<List<PhotoEntity>> GetAllAsync()
    {
        return await _context.Photos
            .Include(p => p.PhotoTags)
            .ThenInclude(pt => pt.Tag)
            .ToListAsync();
    }

    public async Task<List<PhotoEntity>> SearchAsync(string query)
    {
        var lowerQuery = query.ToLowerInvariant();
        return await _context.Photos
            .Include(p => p.PhotoTags)
            .ThenInclude(pt => pt.Tag)
            .Where(p => p.Name.ToLower().Contains(lowerQuery) || p.Tags.Any(t => t.ToLower().Contains(lowerQuery)))
            .ToListAsync();
    }
}