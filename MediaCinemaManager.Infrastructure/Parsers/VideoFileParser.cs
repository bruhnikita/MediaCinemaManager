// Infrastructure/Parsers/VideoFileParser.cs
using MediaCinemaManager.Infrastructure.Parsers.Base;
using MediaCinemaManager.Infrastructure.PreviewGeneration;
using MediaCinemaManager.Shared.Models;
using MediaCinemaManager.Shared.Models.Base;
using MediaInfo;
using System.IO;

namespace MediaCinemaManager.Infrastructure.Parsers;

public class VideoFileParser : BaseFileParser
{
    private static readonly string[] SupportedExtensions = { ".mp4", ".mkv", ".avi", ".mov", ".wmv", ".flv", ".gif" };

    // ✅ Добавь конструктор, принимающий PreviewGenerator
    public VideoFileParser(PreviewGenerator previewGenerator) : base(previewGenerator)
    {
    }

    public override bool CanParse(string filePath)
    {
        var ext = Path.GetExtension(filePath).ToLowerInvariant();
        return SupportedExtensions.Contains(ext);
    }

    public override async Task<MediaItemBase?> ParseAsync(string filePath)
    {
        try
        {
            var fileInfo = GetFileInfo(filePath);

            var mediaInfo = new MediaInfo.MediaInfo();
            mediaInfo.Open(filePath);

            var durationStr = mediaInfo.Get(StreamKind.General, 0, "Duration");
            var width = mediaInfo.Get(StreamKind.Video, 0, "Width");
            var height = mediaInfo.Get(StreamKind.Video, 0, "Height");

            long durationMs = long.TryParse(durationStr, out var dur) ? dur : 0;
            var resolution = string.IsNullOrEmpty(width) || string.IsNullOrEmpty(height)
                ? null
                : $"{width}x{height}";

            var video = new Video
            {
                Name = fileInfo.Name,
                FilePath = filePath,
                SizeBytes = fileInfo.Length,
                DateModified = fileInfo.LastWriteTime,
                Duration = TimeSpan.FromMilliseconds(durationMs),
                Resolution = resolution,
                Preview = await _previewGenerator.GeneratePreviewAsync(filePath) // ← Используем
            };

            mediaInfo.Close();

            return video;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка парсинга видео {filePath}: {ex.Message}");
            return null;
        }
    }
}