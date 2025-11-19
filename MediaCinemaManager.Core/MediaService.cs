// Core/Services/MediaService.cs
using MediaCinemaManager.Core.Repositories;
using MediaCinemaManager.Database.Context;
using MediaCinemaManager.Database.Entities;
using MediaCinemaManager.Infrastructure.Interfaces;
using MediaCinemaManager.Infrastructure.Parsers;
using MediaCinemaManager.Infrastructure.PreviewGeneration;
using MediaCinemaManager.Shared.Interfaces;
using MediaCinemaManager.Shared.Models.Base;
using MediaCinemaManager.Shared.Models;
using MediaCinemaManager.Shared.Enums;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.IO;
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
        // Валидация входных данных
        if (string.IsNullOrWhiteSpace(filePath))
        {
            System.Diagnostics.Debug.WriteLine("UpsertFromFileAsync: путь к файлу пустой");
            return;
        }

        if (!File.Exists(filePath))
        {
            System.Diagnostics.Debug.WriteLine($"UpsertFromFileAsync: файл не найден: {filePath}");
            return;
        }

        var parser = _parsers.FirstOrDefault(p => p.CanParse(filePath));
        if (parser == null) return;

        var mediaItem = await parser.ParseAsync(filePath);
        if (mediaItem == null) return;

        switch (mediaItem)
        {
            case Shared.Models.Video v:
            {
                var existing = await _context.Videos.Include(x => x.VideoTags)
                    .FirstOrDefaultAsync(x => x.FilePath == v.FilePath);
                if (existing == null)
                {
                    existing = new VideoEntity();
                    _context.Videos.Add(existing);
                }
                existing.Name = v.Name;
                existing.FilePath = v.FilePath;
                existing.SizeBytes = v.SizeBytes;
                existing.DateModified = v.DateModified;
                existing.Description = v.Description;
                existing.Preview = v.Preview;
                existing.Duration = v.Duration;
                existing.Resolution = v.Resolution;
                break;
            }
            case Shared.Models.Audio a:
            {
                var existing = await _context.Audios.Include(x => x.AudioTags)
                    .FirstOrDefaultAsync(x => x.FilePath == a.FilePath);
                if (existing == null)
                {
                    existing = new AudioEntity();
                    _context.Audios.Add(existing);
                }
                existing.Name = a.Name;
                existing.FilePath = a.FilePath;
                existing.SizeBytes = a.SizeBytes;
                existing.DateModified = a.DateModified;
                existing.Description = a.Description;
                existing.Preview = a.Preview;
                existing.Duration = a.Duration;
                existing.Artist = a.Artist;
                existing.Album = a.Album;
                break;
            }
            case Shared.Models.Photo p:
            {
                var existing = await _context.Photos.Include(x => x.PhotoTags)
                    .FirstOrDefaultAsync(x => x.FilePath == p.FilePath);
                if (existing == null)
                {
                    existing = new PhotoEntity();
                    _context.Photos.Add(existing);
                }
                existing.Name = p.Name;
                existing.FilePath = p.FilePath;
                existing.SizeBytes = p.SizeBytes;
                existing.DateModified = p.DateModified;
                existing.Description = p.Description;
                existing.Preview = p.Preview;
                existing.Width = p.Width;
                existing.Height = p.Height;
                existing.TakenDate = p.TakenDate;
                break;
            }
            case Shared.Models.ApplicationItem app:
            {
                var existing = await _context.Applications.Include(x => x.ApplicationTags)
                    .FirstOrDefaultAsync(x => x.FilePath == app.FilePath);
                if (existing == null)
                {
                    existing = new ApplicationEntity();
                    _context.Applications.Add(existing);
                }
                existing.Name = app.Name;
                existing.FilePath = app.FilePath;
                existing.SizeBytes = app.SizeBytes;
                existing.DateModified = app.DateModified;
                existing.Description = app.Description;
                existing.Preview = app.Preview;
                existing.Version = app.Version;
                existing.Publisher = app.Publisher;
                break;
            }
        }

        await _context.SaveChangesAsync();
    }

    public async Task RemoveByPathAsync(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            System.Diagnostics.Debug.WriteLine("RemoveByPathAsync: путь к файлу пустой");
            return;
        }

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
                Tags = v.VideoTags.Select(vt => vt.Tag.Name).ToList()
            }).ToListAsync();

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
                Tags = a.AudioTags.Select(at => at.Tag.Name).ToList()
            }).ToListAsync();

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
                Tags = p.PhotoTags.Select(pt => pt.Tag.Name).ToList()
            }).ToListAsync();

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
                Tags = a.ApplicationTags.Select(at => at.Tag.Name).ToList()
            }).ToListAsync();

        return videos.Cast<MediaItemBase>().Concat(audios).Concat(photos).Concat(apps).ToList();
    }

    public async Task<List<MediaItemBase>> SearchAsync(string query)
    {
        var lowerQuery = query.ToLowerInvariant();

        var videos = await _context.Videos
            .Where(v => EF.Functions.Like(v.Name.ToLower(), "%" + lowerQuery + "%")
                || v.VideoTags.Any(vt => EF.Functions.Like(vt.Tag.Name.ToLower(), "%" + lowerQuery + "%")))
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
                Tags = v.VideoTags.Select(vt => vt.Tag.Name).ToList()
            }).ToListAsync();

        var audios = await _context.Audios
            .Where(a => EF.Functions.Like(a.Name.ToLower(), "%" + lowerQuery + "%")
                || a.AudioTags.Any(at => EF.Functions.Like(at.Tag.Name.ToLower(), "%" + lowerQuery + "%")))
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
                Tags = a.AudioTags.Select(at => at.Tag.Name).ToList()
            }).ToListAsync();

        var photos = await _context.Photos
            .Where(p => EF.Functions.Like(p.Name.ToLower(), "%" + lowerQuery + "%")
                || p.PhotoTags.Any(pt => EF.Functions.Like(pt.Tag.Name.ToLower(), "%" + lowerQuery + "%")))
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
                Tags = p.PhotoTags.Select(pt => pt.Tag.Name).ToList()
            }).ToListAsync();

        var apps = await _context.Applications
            .Where(a => EF.Functions.Like(a.Name.ToLower(), "%" + lowerQuery + "%")
                || a.ApplicationTags.Any(at => EF.Functions.Like(at.Tag.Name.ToLower(), "%" + lowerQuery + "%")))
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
                Tags = a.ApplicationTags.Select(at => at.Tag.Name).ToList()
            }).ToListAsync();

        return videos.Cast<MediaItemBase>().Concat(audios).Concat(photos).Concat(apps).ToList();
    }

    public async Task<List<MediaItemBase>> SearchAsync(SearchFilters filters)
    {
        string? q = string.IsNullOrWhiteSpace(filters.Query) ? null : filters.Query.ToLowerInvariant();

        var videosQ = _context.Videos.AsQueryable();
        if (q != null)
        {
            videosQ = videosQ.Where(v => EF.Functions.Like(v.Name.ToLower(), "%" + q + "%")
                || v.VideoTags.Any(vt => EF.Functions.Like(vt.Tag.Name.ToLower(), "%" + q + "%"))
                || (v.Description != null && EF.Functions.Like(v.Description.ToLower(), "%" + q + "%")));
        }
        if (filters.MinSizeBytes.HasValue) videosQ = videosQ.Where(v => v.SizeBytes >= filters.MinSizeBytes.Value);
        if (filters.MaxSizeBytes.HasValue) videosQ = videosQ.Where(v => v.SizeBytes <= filters.MaxSizeBytes.Value);
        if (filters.MinDateModified.HasValue) videosQ = videosQ.Where(v => v.DateModified >= filters.MinDateModified.Value);
        if (filters.MaxDateModified.HasValue) videosQ = videosQ.Where(v => v.DateModified <= filters.MaxDateModified.Value);
        if (filters.MinDuration.HasValue) videosQ = videosQ.Where(v => v.Duration >= filters.MinDuration.Value);
        if (filters.MaxDuration.HasValue) videosQ = videosQ.Where(v => v.Duration <= filters.MaxDuration.Value);
        if (filters.Tags.Count > 0)
        {
            var tagSet = filters.Tags.Select(t => t.ToLower()).ToList();
            videosQ = videosQ.Where(v => v.VideoTags.Any(vt => tagSet.Contains(vt.Tag.Name.ToLower())));
        }

        var audiosQ = _context.Audios.AsQueryable();
        if (q != null)
        {
            audiosQ = audiosQ.Where(a => EF.Functions.Like(a.Name.ToLower(), "%" + q + "%")
                || a.AudioTags.Any(at => EF.Functions.Like(at.Tag.Name.ToLower(), "%" + q + "%"))
                || (a.Description != null && EF.Functions.Like(a.Description.ToLower(), "%" + q + "%"))
                || (a.Artist != null && EF.Functions.Like(a.Artist.ToLower(), "%" + q + "%"))
                || (a.Album != null && EF.Functions.Like(a.Album.ToLower(), "%" + q + "%")));
        }
        if (filters.MinSizeBytes.HasValue) audiosQ = audiosQ.Where(a => a.SizeBytes >= filters.MinSizeBytes.Value);
        if (filters.MaxSizeBytes.HasValue) audiosQ = audiosQ.Where(a => a.SizeBytes <= filters.MaxSizeBytes.Value);
        if (filters.MinDateModified.HasValue) audiosQ = audiosQ.Where(a => a.DateModified >= filters.MinDateModified.Value);
        if (filters.MaxDateModified.HasValue) audiosQ = audiosQ.Where(a => a.DateModified <= filters.MaxDateModified.Value);
        if (filters.MinDuration.HasValue) audiosQ = audiosQ.Where(a => a.Duration >= filters.MinDuration.Value);
        if (filters.MaxDuration.HasValue) audiosQ = audiosQ.Where(a => a.Duration <= filters.MaxDuration.Value);
        if (filters.Tags.Count > 0)
        {
            var tagSet = filters.Tags.Select(t => t.ToLower()).ToList();
            audiosQ = audiosQ.Where(a => a.AudioTags.Any(at => tagSet.Contains(at.Tag.Name.ToLower())));
        }

        var photosQ = _context.Photos.AsQueryable();
        if (q != null)
        {
            photosQ = photosQ.Where(p => EF.Functions.Like(p.Name.ToLower(), "%" + q + "%")
                || p.PhotoTags.Any(pt => EF.Functions.Like(pt.Tag.Name.ToLower(), "%" + q + "%"))
                || (p.Description != null && EF.Functions.Like(p.Description.ToLower(), "%" + q + "%")));
        }
        if (filters.MinSizeBytes.HasValue) photosQ = photosQ.Where(p => p.SizeBytes >= filters.MinSizeBytes.Value);
        if (filters.MaxSizeBytes.HasValue) photosQ = photosQ.Where(p => p.SizeBytes <= filters.MaxSizeBytes.Value);
        if (filters.MinDateModified.HasValue) photosQ = photosQ.Where(p => p.DateModified >= filters.MinDateModified.Value);
        if (filters.MaxDateModified.HasValue) photosQ = photosQ.Where(p => p.DateModified <= filters.MaxDateModified.Value);
        if (filters.Tags.Count > 0)
        {
            var tagSet = filters.Tags.Select(t => t.ToLower()).ToList();
            photosQ = photosQ.Where(p => p.PhotoTags.Any(pt => tagSet.Contains(pt.Tag.Name.ToLower())));
        }

        var appsQ = _context.Applications.AsQueryable();
        if (q != null)
        {
            appsQ = appsQ.Where(a => EF.Functions.Like(a.Name.ToLower(), "%" + q + "%")
                || a.ApplicationTags.Any(at => EF.Functions.Like(at.Tag.Name.ToLower(), "%" + q + "%"))
                || (a.Description != null && EF.Functions.Like(a.Description.ToLower(), "%" + q + "%"))
                || (a.Version != null && EF.Functions.Like(a.Version.ToLower(), "%" + q + "%"))
                || (a.Publisher != null && EF.Functions.Like(a.Publisher.ToLower(), "%" + q + "%")));
        }
        if (filters.MinSizeBytes.HasValue) appsQ = appsQ.Where(a => a.SizeBytes >= filters.MinSizeBytes.Value);
        if (filters.MaxSizeBytes.HasValue) appsQ = appsQ.Where(a => a.SizeBytes <= filters.MaxSizeBytes.Value);
        if (filters.MinDateModified.HasValue) appsQ = appsQ.Where(a => a.DateModified >= filters.MinDateModified.Value);
        if (filters.MaxDateModified.HasValue) appsQ = appsQ.Where(a => a.DateModified <= filters.MaxDateModified.Value);
        if (filters.Tags.Count > 0)
        {
            var tagSet = filters.Tags.Select(t => t.ToLower()).ToList();
            appsQ = appsQ.Where(a => a.ApplicationTags.Any(at => tagSet.Contains(at.Tag.Name.ToLower())));
        }

        // Sorting helpers
        IOrderedQueryable<VideoEntity> SortVideos(IQueryable<VideoEntity> q)
            => filters.SortBy switch
            {
                SortField.Name => filters.SortDesc ? q.OrderByDescending(x => x.Name) : q.OrderBy(x => x.Name),
                SortField.Size => filters.SortDesc ? q.OrderByDescending(x => x.SizeBytes) : q.OrderBy(x => x.SizeBytes),
                SortField.Duration => filters.SortDesc ? q.OrderByDescending(x => x.Duration) : q.OrderBy(x => x.Duration),
                _ => filters.SortDesc ? q.OrderByDescending(x => x.DateModified) : q.OrderBy(x => x.DateModified)
            };
        IOrderedQueryable<AudioEntity> SortAudios(IQueryable<AudioEntity> q)
            => filters.SortBy switch
            {
                SortField.Name => filters.SortDesc ? q.OrderByDescending(x => x.Name) : q.OrderBy(x => x.Name),
                SortField.Size => filters.SortDesc ? q.OrderByDescending(x => x.SizeBytes) : q.OrderBy(x => x.SizeBytes),
                SortField.Duration => filters.SortDesc ? q.OrderByDescending(x => x.Duration) : q.OrderBy(x => x.Duration),
                _ => filters.SortDesc ? q.OrderByDescending(x => x.DateModified) : q.OrderBy(x => x.DateModified)
            };
        IOrderedQueryable<PhotoEntity> SortPhotos(IQueryable<PhotoEntity> q)
            => filters.SortBy switch
            {
                SortField.Name => filters.SortDesc ? q.OrderByDescending(x => x.Name) : q.OrderBy(x => x.Name),
                SortField.Size => filters.SortDesc ? q.OrderByDescending(x => x.SizeBytes) : q.OrderBy(x => x.SizeBytes),
                _ => filters.SortDesc ? q.OrderByDescending(x => x.DateModified) : q.OrderBy(x => x.DateModified)
            };
        IOrderedQueryable<ApplicationEntity> SortApps(IQueryable<ApplicationEntity> q)
            => filters.SortBy switch
            {
                SortField.Name => filters.SortDesc ? q.OrderByDescending(x => x.Name) : q.OrderBy(x => x.Name),
                SortField.Size => filters.SortDesc ? q.OrderByDescending(x => x.SizeBytes) : q.OrderBy(x => x.SizeBytes),
                _ => filters.SortDesc ? q.OrderByDescending(x => x.DateModified) : q.OrderBy(x => x.DateModified)
            };

        var results = new List<MediaItemBase>();
        if (filters.IncludeVideos)
        {
            var list = await SortVideos(videosQ).Select(v => new Shared.Models.Video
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
                Tags = v.VideoTags.Select(vt => vt.Tag.Name).ToList()
            }).ToListAsync();
            results.AddRange(list);
        }
        if (filters.IncludeAudios)
        {
            var list = await SortAudios(audiosQ).Select(a => new Shared.Models.Audio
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
                Tags = a.AudioTags.Select(at => at.Tag.Name).ToList()
            }).ToListAsync();
            results.AddRange(list);
        }
        if (filters.IncludePhotos)
        {
            var list = await SortPhotos(photosQ).Select(p => new Shared.Models.Photo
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
                Tags = p.PhotoTags.Select(pt => pt.Tag.Name).ToList()
            }).ToListAsync();
            results.AddRange(list);
        }
        if (filters.IncludeApplications)
        {
            var list = await SortApps(appsQ).Select(a => new Shared.Models.ApplicationItem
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
                Tags = a.ApplicationTags.Select(at => at.Tag.Name).ToList()
            }).ToListAsync();
            results.AddRange(list);
        }

        return results;
    }


    public async Task UpdateMetadataAsync(int id, string? description, List<string> tags)
    {
        var video = await _context.Videos.FirstOrDefaultAsync(v => v.Id == id);
        if (video != null)
        {
            video.Description = description;
            _context.VideoTags.RemoveRange(_context.VideoTags.Where(vt => vt.VideoId == id));
            foreach (var tag in tags.Distinct())
            {
                var tagEntity = await _tagRepo.GetOrCreateTagAsync(tag);
                _context.VideoTags.Add(new VideoTagEntity { VideoId = id, TagId = tagEntity.Id, Tag = tagEntity });
            }
            await _context.SaveChangesAsync();
            return;
        }

        var audio = await _context.Audios.FirstOrDefaultAsync(a => a.Id == id);
        if (audio != null)
        {
            audio.Description = description;
            _context.AudioTags.RemoveRange(_context.AudioTags.Where(at => at.AudioId == id));
            foreach (var tag in tags.Distinct())
            {
                var tagEntity = await _tagRepo.GetOrCreateTagAsync(tag);
                _context.AudioTags.Add(new AudioTagEntity { AudioId = id, TagId = tagEntity.Id, Tag = tagEntity });
            }
            await _context.SaveChangesAsync();
            return;
        }

        var photo = await _context.Photos.FirstOrDefaultAsync(p => p.Id == id);
        if (photo != null)
        {
            photo.Description = description;
            _context.PhotoTags.RemoveRange(_context.PhotoTags.Where(pt => pt.PhotoId == id));
            foreach (var tag in tags.Distinct())
            {
                var tagEntity = await _tagRepo.GetOrCreateTagAsync(tag);
                _context.PhotoTags.Add(new PhotoTagEntity { PhotoId = id, TagId = tagEntity.Id, Tag = tagEntity });
            }
            await _context.SaveChangesAsync();
            return;
        }

        var app = await _context.Applications.FirstOrDefaultAsync(a => a.Id == id);
        if (app != null)
        {
            app.Description = description;
            _context.ApplicationTags.RemoveRange(_context.ApplicationTags.Where(at => at.ApplicationId == id));
            foreach (var tag in tags.Distinct())
            {
                var tagEntity = await _tagRepo.GetOrCreateTagAsync(tag);
                _context.ApplicationTags.Add(new ApplicationTagEntity { ApplicationId = id, TagId = tagEntity.Id, Tag = tagEntity });
            }
            await _context.SaveChangesAsync();
            return;
        }

        throw new ArgumentException($"Медиа с ID {id} не найдено.");
    }
}