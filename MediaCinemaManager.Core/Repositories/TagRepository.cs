// Core/Repositories/TagRepository.cs
using MediaCinemaManager.Core.Repositories;
using MediaCinemaManager.Database.Context;
using MediaCinemaManager.Database.Entities;
using Microsoft.EntityFrameworkCore;

namespace MediaCinemaManager.Core.Repositories;

public class TagRepository : ITagRepository
{
    private readonly MediaDbContext _context;

    public TagRepository(MediaDbContext context)
    {
        _context = context;
    }

    public async Task<TagEntity> GetOrCreateTagAsync(string tagName)
    {
        var tag = await _context.Tags.FirstOrDefaultAsync(t => t.Name == tagName);
        if (tag == null)
        {
            tag = new TagEntity { Name = tagName };
            _context.Tags.Add(tag);
            await _context.SaveChangesAsync();
        }
        return tag;
    }
}