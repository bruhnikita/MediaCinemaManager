// Infrastructure/Parsers/AudioFileParser.cs
using MediaCinemaManager.Infrastructure.Parsers.Base;
using MediaCinemaManager.Shared.Models;
using MediaCinemaManager.Shared.Models.Base;
using TagLib;

namespace MediaCinemaManager.Infrastructure.Parsers;

public class AudioFileParser : BaseFileParser
{
    private static readonly string[] SupportedExtensions = { ".mp3", ".flac", ".wav", ".ogg", ".m4a", ".wma" };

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
                Artist = file.Tag?.FirstPerformer ?? file.Tag?.FirstPerformer ?? "",
                Album = file.Tag?.Album ?? "",
                Preview = await GeneratePreviewAsync(filePath)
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