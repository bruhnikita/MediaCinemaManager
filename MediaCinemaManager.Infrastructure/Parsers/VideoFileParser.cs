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

            // Пытаемся получить длительность в разных форматах
            var durationStr = mediaInfo.Get(StreamKind.General, 0, "Duration");
            long durationMs = 0;
            
            // Если Duration пустой, пробуем другие параметры
            if (string.IsNullOrEmpty(durationStr) || !long.TryParse(durationStr, out durationMs) || durationMs == 0)
            {
                // Пробуем получить длительность в миллисекундах через другие параметры
                var durationString3 = mediaInfo.Get(StreamKind.General, 0, "Duration/String3"); // HH:MM:SS.MMM
                if (!string.IsNullOrEmpty(durationString3))
                {
                    // Парсим формат HH:MM:SS.MMM
                    var parts = durationString3.Split(':');
                    if (parts.Length == 3)
                    {
                        if (int.TryParse(parts[0], out var hours) &&
                            int.TryParse(parts[1], out var minutes) &&
                            double.TryParse(parts[2], out var seconds))
                        {
                            durationMs = (long)((hours * 3600 + minutes * 60 + seconds) * 1000);
                        }
                    }
                }
                
                // Если все еще 0, пробуем Duration/String1 (HH:MM:SS)
                if (durationMs == 0)
                {
                    var durationString1 = mediaInfo.Get(StreamKind.General, 0, "Duration/String1");
                    if (!string.IsNullOrEmpty(durationString1))
                    {
                        var parts = durationString1.Split(':');
                        if (parts.Length == 3)
                        {
                            if (int.TryParse(parts[0], out var hours) &&
                                int.TryParse(parts[1], out var minutes) &&
                                int.TryParse(parts[2], out var seconds))
                            {
                                durationMs = (long)((hours * 3600 + minutes * 60 + seconds) * 1000);
                            }
                        }
                    }
                }
            }
            
            var width = mediaInfo.Get(StreamKind.Video, 0, "Width");
            var height = mediaInfo.Get(StreamKind.Video, 0, "Height");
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