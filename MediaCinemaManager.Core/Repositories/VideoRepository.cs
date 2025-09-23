// Core/Repositories/VideoRepository.cs
using MediaCinemaManager.Core.Repositories;
using MediaCinemaManager.Database.Context;
using MediaCinemaManager.Database.Entities;
using Microsoft.EntityFrameworkCore;

namespace MediaCinemaManager.Core.Repositories;

public class VideoRepository : IVideoRepository
{
    private readonly MediaDbContext _context;

    public VideoRepository(MediaDbContext context)
    {
        _context = context;
    }

    public async Task<VideoEntity?> GetByFilePathAsync(string filePath)
    {
        return await _context.Videos
            .Include(v => v.VideoTags)
            .ThenInclude(vt => vt.Tag)
            .FirstOrDefaultAsync(v => v.FilePath == filePath);
    }

    public async Task AddAsync(VideoEntity video)
    {
        _context.Videos.Add(video);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(VideoEntity video)
    {
        _context.Videos.Update(video);
        await _context.SaveChangesAsync();
    }

    public async Task RemoveAsync(VideoEntity video)
    {
        _context.Videos.Remove(video);
        await _context.SaveChangesAsync();
    }

    public async Task<List<VideoEntity>> GetAllAsync()
    {
        return await _context.Videos
            .Include(v => v.VideoTags)
            .ThenInclude(vt => vt.Tag)
            .ToListAsync();
    }

    public async Task<List<VideoEntity>> SearchAsync(string query)
    {
        var lowerQuery = query.ToLowerInvariant();
        return await _context.Videos
            .Include(v => v.VideoTags)
            .ThenInclude(vt => vt.Tag)
            .Where(v => v.Name.ToLower().Contains(lowerQuery) || v.Tags.Any(t => t.ToLower().Contains(lowerQuery)))
            .ToListAsync();
    }
}