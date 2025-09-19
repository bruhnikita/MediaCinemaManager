// Infrastructure/Parsers/ImageFileParser.cs
using MediaCinemaManager.Infrastructure.Parsers.Base;
using MediaCinemaManager.Shared.Models;
using MediaCinemaManager.Shared.Models.Base;
using SkiaSharp;

namespace MediaCinemaManager.Infrastructure.Parsers;

public class ImageFileParser : BaseFileParser
{
    private static readonly string[] SupportedExtensions = { ".jpg", ".jpeg", ".png", ".bmp", ".webp", ".gif" };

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

            using var stream = File.OpenRead(filePath);
            using var skBitmap = SKBitmap.Decode(stream);

            var photo = new Photo
            {
                Name = fileInfo.Name,
                FilePath = filePath,
                SizeBytes = fileInfo.Length,
                DateModified = fileInfo.LastWriteTime,
                Width = skBitmap.Width,
                Height = skBitmap.Height,
                TakenDate = GetExifDate(filePath),
                Preview = await GeneratePreviewAsync(filePath)
            };

            return photo;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка парсинга изображения {filePath}: {ex.Message}");
            return null;
        }
    }

    private DateTime? GetExifDate(string filePath)
    {
        return null;
    }
}