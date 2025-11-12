// Infrastructure/Parsers/AudioFileParser.cs
using MediaCinemaManager.Infrastructure.Parsers.Base;
using MediaCinemaManager.Infrastructure.PreviewGeneration;
using MediaCinemaManager.Shared.Models;
using MediaCinemaManager.Shared.Models.Base;
using System.IO;
using TagLib;

namespace MediaCinemaManager.Infrastructure.Parsers;

public class AudioFileParser : BaseFileParser
{
    private static readonly string[] SupportedExtensions = { ".mp3", ".flac", ".wav", ".ogg", ".m4a", ".wma", ".aac", ".opus" };

    public AudioFileParser(PreviewGenerator previewGenerator) : base(previewGenerator)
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

            using var file = TagLib.File.Create(filePath);

            var audio = new Audio
            {
                Name = fileInfo.Name,
                FilePath = filePath,
                SizeBytes = fileInfo.Length,
                DateModified = fileInfo.LastWriteTime,
                Duration = file.Properties.Duration,
                Artist = file.Tag?.FirstPerformer ?? "",
                Album = file.Tag?.Album ?? "",
                Preview = await _previewGenerator.GeneratePreviewAsync(filePath) // ← Используем
            };

            return audio;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка парсинга аудио {filePath}: {ex.Message}");
            return null;
        }
    }
}