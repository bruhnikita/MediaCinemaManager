// Infrastructure/Parsers/VideoFileParser.cs
using MediaCinemaManager.Infrastructure.Parsers.Base;
using MediaCinemaManager.Shared.Models;
using MediaCinemaManager.Shared.Models.Base;
using MediaInfo.Wrapper;

namespace MediaCinemaManager.Infrastructure.Parsers;

public class VideoFileParser : BaseFileParser
{
    private static readonly string[] SupportedExtensions = { ".mp4", ".mkv", ".avi", ".mov", ".wmv", ".flv" };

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

            var durationMs = long.TryParse(mediaInfo.Get(StreamKind.General, 0, "Duration"), out var dur) ? dur : 0;
            var resolution = $"{mediaInfo.Get(StreamKind.Video, 0, "Width")}x{mediaInfo.Get(StreamKind.Video, 0, "Height")}";
            var fileSize = fileInfo.Length;
            var lastModified = fileInfo.LastWriteTime;

            mediaInfo.Close();

            var video = new Video
            {
                Name = fileInfo.Name,
                FilePath = filePath,
                SizeBytes = fileSize,
                DateModified = lastModified,
                Duration = TimeSpan.FromMilliseconds(durationMs),
                Resolution = resolution == "x" ? null : resolution,
                Preview = await GeneratePreviewAsync(filePath) 
            };

            return video;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка парсинга видео {filePath}: {ex.Message}");
            return null;
        }
    }
}