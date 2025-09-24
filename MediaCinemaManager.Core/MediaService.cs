// Core/Services/MediaService.cs
using MediaCinemaManager.Core.Repositories;
using MediaCinemaManager.Database.Context;
using MediaCinemaManager.Database.Entities;
using MediaCinemaManager.Infrastructure.Interfaces;
using MediaCinemaManager.Infrastructure.Parsers;
using MediaCinemaManager.Infrastructure.PreviewGeneration;
using MediaCinemaManager.Shared.Interfaces;
using MediaCinemaManager.Shared.Models.Base;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MediaCinemaManager.Core.Services;

public class MediaService : IMediaService
{
    private readonly MediaDbContext _context;
    private readonly IVideoRepository _videoRepo;
    private readonly IAudioRepository _audioRepo;
    private readonly IPhotoRepository _photoRepo;
    private readonly IApplicationRepository _appRepo;
    private readonly ITagRepository _tagRepo;
    private readonly List<IFileParser> _parsers;
    private readonly PreviewGenerator _previewGenerator;

    public MediaService(
        MediaDbContext context,
        PreviewGenerator previewGenerator,
        IVideoRepository videoRepo,
        IAudioRepository audioRepo,
        IPhotoRepository photoRepo,
        IApplicationRepository appRepo,
        ITagRepository tagRepo)
    {
        _context = context;
        _previewGenerator = previewGenerator;
        _videoRepo = videoRepo;
        _audioRepo = audioRepo;
        _photoRepo = photoRepo;
        _appRepo = appRepo;
        _tagRepo = tagRepo;

        _parsers = new List<IFileParser>
        {
            new VideoFileParser(previewGenerator),
            new AudioFileParser(previewGenerator),
            new ImageFileParser(previewGenerator),
            new ApplicationFileParser(previewGenerator)
        };
    }

    public async Task UpsertFromFileAsync(string filePath)
    {
        var parser = _parsers.FirstOrDefault(p => p.CanParse(filePath));
        if (parser == null) return;

        var mediaItem = await parser.ParseAsync(filePath);
        if (mediaItem == null) return;

        await Task.CompletedTask;
    }

    public async Task RemoveByPathAsync(string filePath)
    {
        var video = await _context.Videos.FirstOrDefaultAsync(v => v.FilePath == filePath);
        if (video != null) _context.Videos.Remove(video);

        var audio = await _context.Audios.FirstOrDefaultAsync(a => a.FilePath == filePath);
        if (audio != null) _context.Audios.Remove(audio);

        var photo = await _context.Photos.FirstOrDefaultAsync(p => p.FilePath == filePath);
        if (photo != null) _context.Photos.Remove(photo);

        var app = await _context.Applications.FirstOrDefaultAsync(a => a.FilePath == filePath);
        if (app != null) _context.Applications.Remove(app);

        await _context.SaveChangesAsync();
    }

    public async Task<List<MediaItemBase>> GetAllAsync()
    {
        var videos = await _context.Videos
            .Select(v => new Shared.Models.Video
            {
                Id = v.Id,
                Name = v.Name,
                FilePath = v.FilePath,
                SizeBytes = v.SizeBytes,
                DateModified = v.DateModified,
                Description = v.Description,
                Preview = v.Preview,
                Duration = v.Duration,
                Resolution = v.Resolution,
                Tags = v.Tags
            }).Cast<MediaItemBase>().ToListAsync();

        var audios = await _context.Audios
            .Select(a => new Shared.Models.Audio
            {
                Id = a.Id,
                Name = a.Name,
                FilePath = a.FilePath,
                SizeBytes = a.SizeBytes,
                DateModified = a.DateModified,
                Description = a.Description,
                Preview = a.Preview,
                Duration = a.Duration,
                Artist = a.Artist,
                Album = a.Album,
                Tags = a.Tags
            }).Cast<MediaItemBase>().ToListAsync();

        var photos = await _context.Photos
            .Select(p => new Shared.Models.Photo
            {
                Id = p.Id,
                Name = p.Name,
                FilePath = p.FilePath,
                SizeBytes = p.SizeBytes,
                DateModified = p.DateModified,
                Description = p.Description,
                Preview = p.Preview,
                Width = p.Width,
                Height = p.Height,
                TakenDate = p.TakenDate,
                Tags = p.Tags
            }).Cast<MediaItemBase>().ToListAsync();

        var apps = await _context.Applications
            .Select(a => new Shared.Models.ApplicationItem
            {
                Id = a.Id,
                Name = a.Name,
                FilePath = a.FilePath,
                SizeBytes = a.SizeBytes,
                DateModified = a.DateModified,
                Description = a.Description,
                Preview = a.Preview,
                Version = a.Version,
                Publisher = a.Publisher,
                Tags = a.Tags
            }).Cast<MediaItemBase>().ToListAsync();

        return videos.Concat(audios).Concat(photos).Concat(apps).ToList();
    }

    public async Task<List<MediaItemBase>> SearchAsync(string query)
    {
        var lowerQuery = query.ToLowerInvariant();

        var videos = await _context.Videos
            .Where(v => v.Name.ToLower().Contains(lowerQuery) || v.Tags.Any(t => t.ToLower().Contains(lowerQuery)))
            .Select(v => new Shared.Models.Video
            {
                Id = v.Id,
                Name = v.Name,
                FilePath = v.FilePath,
                SizeBytes = v.SizeBytes,
                DateModified = v.DateModified,
                Description = v.Description,
                Preview = v.Preview,
                Duration = v.Duration,
                Resolution = v.Resolution,
                Tags = v.Tags
            }).Cast<MediaItemBase>().ToListAsync();

        var audios = await _context.Audios
            .Where(a => a.Name.ToLower().Contains(lowerQuery) || a.Tags.Any(t => t.ToLower().Contains(lowerQuery)))
            .Select(a => new Shared.Models.Audio
            {
                Id = a.Id,
                Name = a.Name,
                FilePath = a.FilePath,
                SizeBytes = a.SizeBytes,
                DateModified = a.DateModified,
                Description = a.Description,
                Preview = a.Preview,
                Duration = a.Duration,
                Artist = a.Artist,
                Album = a.Album,
                Tags = a.Tags
            }).Cast<MediaItemBase>().ToListAsync();

        var photos = await _context.Photos
            .Where(p => p.Name.ToLower().Contains(lowerQuery) || p.Tags.Any(t => t.ToLower().Contains(lowerQuery)))
            .Select(p => new Shared.Models.Photo
            {
                Id = p.Id,
                Name = p.Name,
                FilePath = p.FilePath,
                SizeBytes = p.SizeBytes,
                DateModified = p.DateModified,
                Description = p.Description,
                Preview = p.Preview,
                Width = p.Width,
                Height = p.Height,
                TakenDate = p.TakenDate,
                Tags = p.Tags
            }).Cast<MediaItemBase>().ToListAsync();

        var apps = await _context.Applications
            .Where(a => a.Name.ToLower().Contains(lowerQuery) || a.Tags.Any(t => t.ToLower().Contains(lowerQuery)))
            .Select(a => new Shared.Models.ApplicationItem
            {
                Id = a.Id,
                Name = a.Name,
                FilePath = a.FilePath,
                SizeBytes = a.SizeBytes,
                DateModified = a.DateModified,
                Description = a.Description,
                Preview = a.Preview,
                Version = a.Version,
                Publisher = a.Publisher,
                Tags = a.Tags
            }).Cast<MediaItemBase>().ToListAsync();

        return videos.Concat(audios).Concat(photos).Concat(apps).ToList();
    }


    public async Task UpdateMetadataAsync(int id, string? description, List<string> tags)
    {
        var video = await _context.Videos.FirstOrDefaultAsync(v => v.Id == id);
        if (video != null)
        {
            video.Description = description;
            _context.VideoTags.RemoveRange(video.VideoTags);
            foreach (var tag in tags.Distinct())
            {
                var tagEntity = await _tagRepo.GetOrCreateTagAsync(tag);
                video.VideoTags.Add(new VideoTagEntity { Tag = tagEntity });
            }
            await _context.SaveChangesAsync();
            return;
        }

        var audio = await _context.Audios.FirstOrDefaultAsync(a => a.Id == id);
        if (audio != null)
        {
            audio.Description = description;
            _context.AudioTags.RemoveRange(audio.AudioTags);
            foreach (var tag in tags.Distinct())
            {
                var tagEntity = await _tagRepo.GetOrCreateTagAsync(tag);
                audio.AudioTags.Add(new AudioTagEntity { Tag = tagEntity });
            }
            await _context.SaveChangesAsync();
            return;
        }

        var photo = await _context.Photos.FirstOrDefaultAsync(p => p.Id == id);
        if (photo != null)
        {
            photo.Description = description;
            _context.PhotoTags.RemoveRange(photo.PhotoTags);
            foreach (var tag in tags.Distinct())
            {
                var tagEntity = await _tagRepo.GetOrCreateTagAsync(tag);
                photo.PhotoTags.Add(new PhotoTagEntity { Tag = tagEntity });
            }
            await _context.SaveChangesAsync();
            return;
        }

        var app = await _context.Applications.FirstOrDefaultAsync(a => a.Id == id);
        if (app != null)
        {
            app.Description = description;
            _context.ApplicationTags.RemoveRange(app.ApplicationTags);
            foreach (var tag in tags.Distinct())
            {
                var tagEntity = await _tagRepo.GetOrCreateTagAsync(tag);
                app.ApplicationTags.Add(new ApplicationTagEntity { Tag = tagEntity });
            }
            await _context.SaveChangesAsync();
            return;
        }

        throw new ArgumentException($"Медиа с ID {id} не найдено.");
    }
}