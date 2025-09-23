// Core/Repositories/ApplicationRepository.cs
using MediaCinemaManager.Core.Repositories;
using MediaCinemaManager.Database.Context;
using MediaCinemaManager.Database.Entities;
using Microsoft.EntityFrameworkCore;

namespace MediaCinemaManager.Core.Repositories;

public class ApplicationRepository : IApplicationRepository
{
    private readonly MediaDbContext _context;

    public ApplicationRepository(MediaDbContext context)
    {
        _context = context;
    }

    public async Task<ApplicationEntity?> GetByFilePathAsync(string filePath)
    {
        return await _context.Applications
            .Include(a => a.ApplicationTags)
            .ThenInclude(at => at.Tag)
            .FirstOrDefaultAsync(a => a.FilePath == filePath);
    }

    public async Task AddAsync(ApplicationEntity application)
    {
        _context.Applications.Add(application);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(ApplicationEntity application)
    {
        _context.Applications.Update(application);
        await _context.SaveChangesAsync();
    }

    public async Task RemoveAsync(ApplicationEntity application)
    {
        _context.Applications.Remove(application);
        await _context.SaveChangesAsync();
    }

    public async Task<List<ApplicationEntity>> GetAllAsync()
    {
        return await _context.Applications
            .Include(a => a.ApplicationTags)
            .ThenInclude(at => at.Tag)
            .ToListAsync();
    }

    public async Task<List<ApplicationEntity>> SearchAsync(string query)
    {
        var lowerQuery = query.ToLowerInvariant();
        return await _context.Applications
            .Include(a => a.ApplicationTags)
            .ThenInclude(at => at.Tag)
            .Where(a => a.Name.ToLower().Contains(lowerQuery) || a.Tags.Any(t => t.ToLower().Contains(lowerQuery)))
            .ToListAsync();
    }
}