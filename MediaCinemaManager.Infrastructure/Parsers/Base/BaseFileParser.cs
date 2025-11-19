// Infrastructure/Parsers/Base/BaseFileParser.cs
using MediaCinemaManager.Infrastructure.Interfaces;
using MediaCinemaManager.Infrastructure.PreviewGeneration;
using MediaCinemaManager.Shared.Models.Base;
using System;

namespace MediaCinemaManager.Infrastructure.Parsers.Base;

public abstract class BaseFileParser : IFileParser
{
    protected readonly PreviewGenerator _previewGenerator;

    public BaseFileParser(PreviewGenerator previewGenerator)
    {
        _previewGenerator = previewGenerator;
    }

    public abstract bool CanParse(string filePath);
    public abstract Task<MediaItemBase?> ParseAsync(string filePath);

    protected FileInfo GetFileInfo(string filePath)
    {
        return new FileInfo(filePath);
    }
    protected async Task<byte[]?> GeneratePreviewAsync(string filePath)
    {
        try
        {
            byte[] buffer = new byte[100];
            using var stream = File.OpenRead(filePath);
            int read = await stream.ReadAsync(buffer, 0, buffer.Length);
            if (read > 0)
            {
                return buffer.Take(read).ToArray();
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка при генерации превью {filePath}: {ex.Message}");
        }

        return null;
    }
}