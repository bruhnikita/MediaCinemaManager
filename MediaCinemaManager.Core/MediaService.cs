// Core/Services/MediaService.cs
using MediaCinemaManager.Core.Repositories;
using MediaCinemaManager.Database.Context;
using MediaCinemaManager.Infrastructure.Interfaces;
using MediaCinemaManager.Infrastructure.Parsers;
using MediaCinemaManager.Infrastructure.PreviewGeneration;
using MediaCinemaManager.Shared.Interfaces;

public class MediaService : IMediaService
{
    private readonly MediaDbContext _context;
    private readonly List<IFileParser> _parsers;
    private readonly PreviewGenerator _previewGenerator; // ← Добавь

    public MediaService(
        MediaDbContext context,
        PreviewGenerator previewGenerator, // ← Добавь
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
            new VideoFileParser(_previewGenerator),
            new AudioFileParser(_previewGenerator),
            new ImageFileParser(_previewGenerator),
            new ApplicationFileParser(_previewGenerator)
        };
    }
}