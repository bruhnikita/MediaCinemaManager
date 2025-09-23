// Infrastructure/Parsers/ApplicationFileParser.cs
using MediaCinemaManager.Infrastructure.Parsers.Base;
using MediaCinemaManager.Infrastructure.PreviewGeneration;
using MediaCinemaManager.Shared.Models;
using MediaCinemaManager.Shared.Models.Base;
using System.Diagnostics;

namespace MediaCinemaManager.Infrastructure.Parsers;

public class ApplicationFileParser : BaseFileParser
{
    private static readonly string[] SupportedExtensions = { ".exe", ".msi", ".bat", ".cmd" };

    public ApplicationFileParser(PreviewGenerator previewGenerator) : base(previewGenerator)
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

            var versionInfo = FileVersionInfo.GetVersionInfo(filePath);

            var app = new ApplicationItem
            {
                Name = fileInfo.Name,
                FilePath = filePath,
                SizeBytes = fileInfo.Length,
                DateModified = fileInfo.LastWriteTime,
                Version = versionInfo.FileVersion ?? versionInfo.ProductVersion,
                Publisher = versionInfo.CompanyName,
                Preview = await _previewGenerator.GeneratePreviewAsync(filePath)
            };

            return app;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка парсинга приложения {filePath}: {ex.Message}");
            return null;
        }
    }
}