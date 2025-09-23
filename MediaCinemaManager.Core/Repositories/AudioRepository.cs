// Core/Repositories/AudioRepository.cs
using MediaCinemaManager.Core.Repositories;
using MediaCinemaManager.Database.Context;
using MediaCinemaManager.Database.Entities;
using Microsoft.EntityFrameworkCore;

namespace MediaCinemaManager.Core.Repositories;

public class AudioRepository : IAudioRepository
{
    private readonly MediaDbContext _context;

    public AudioRepository(MediaDbContext context)
    {
        _context = context;
    }

    public async Task<AudioEntity?> GetByFilePathAsync(string filePath)
    {
        return await _context.Audios
            .Include(a => a.AudioTags)
            .ThenInclude(at => at.Tag)
            .FirstOrDefaultAsync(a => a.FilePath == filePath);
    }

    public async Task AddAsync(AudioEntity audio)
    {
        _context.Audios.Add(audio);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(AudioEntity audio)
    {
        _context.Audios.Update(audio);
        await _context.SaveChangesAsync();
    }

    public async Task RemoveAsync(AudioEntity audio)
    {
        _context.Audios.Remove(audio);
        await _context.SaveChangesAsync();
    }

    public async Task<List<AudioEntity>> GetAllAsync()
    {
        return await _context.Audios
            .Include(a => a.AudioTags)
            .ThenInclude(at => at.Tag)
            .ToListAsync();
    }

    public async Task<List<AudioEntity>> SearchAsync(string query)
    {
        var lowerQuery = query.ToLowerInvariant();
        return await _context.Audios
            .Include(a => a.AudioTags)
            .ThenInclude(at => at.Tag)
            .Where(a => a.Name.ToLower().Contains(lowerQuery) || a.Tags.Any(t => t.ToLower().Contains(lowerQuery)))
            .ToListAsync();
    }
}