// Infrastructure/PreviewGeneration/PreviewGenerator.cs
using MediaCinemaManager.Shared.Models;
using SkiaSharp;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Threading.Tasks;
using TagLib;

namespace MediaCinemaManager.Infrastructure.PreviewGeneration;

public class PreviewGenerator
{
    private const int PreviewWidth = 200;
    private const int PreviewHeight = 150;

    // ✅ Асинхронный метод
    public async Task<byte[]?> GeneratePreviewAsync(string filePath)
    {
        return await Task.Run(() => GeneratePreview(filePath));
    }

    // Синхронный метод — выполняет всю работу
    private byte[]? GeneratePreview(string filePath)
    {
        var ext = Path.GetExtension(filePath).ToLowerInvariant();

        return ext switch
        {
            ".jpg" => GenerateImagePreview(filePath),
            ".jpeg" => GenerateImagePreview(filePath),
            ".png" => GenerateImagePreview(filePath),
            ".bmp" => GenerateImagePreview(filePath),
            ".webp" => GenerateImagePreview(filePath),

            ".mp4" => GenerateVideoPreview(filePath),
            ".mkv" => GenerateVideoPreview(filePath),
            ".avi" => GenerateVideoPreview(filePath),
            ".mov" => GenerateVideoPreview(filePath),
            ".wmv" => GenerateVideoPreview(filePath),

            ".exe" => GenerateAppIcon(filePath),
            ".msi" => GenerateAppIcon(filePath),

            ".mp3" => GenerateAudioCover(filePath),
            ".flac" => GenerateAudioCover(filePath),
            ".wav" => GenerateAudioCover(filePath),

            _ => null
        };
    }

    private byte[]? GenerateImagePreview(string filePath)
    {
        try
        {
            using var image = SKBitmap.Decode(filePath);
            if (image == null) return null;

            var info = new SKImageInfo(PreviewWidth, PreviewHeight);
            var resized = image.Resize(info, SKFilterQuality.High);

            using var stream = new MemoryStream();
            using var encoded = SKImage.FromBitmap(resized).Encode(SKEncodedImageFormat.Png, 90);
            encoded.SaveTo(stream); 

            return stream.ToArray();
        }
        catch
        {
            return null;
        }
    }

    private byte[]? GenerateVideoPreview(string filePath)
    {
        try
        {
            var tempPath = Path.GetTempFileName() + ".png";

            Xabe.FFmpeg.FFmpeg.ExecutablesPath = AppDomain.CurrentDomain.BaseDirectory;

            var conversion = Xabe.FFmpeg.FFmpeg.Conversions.New()
                .AddParameter($"-ss 00:00:01 -vframes 1") 
                .SetInput(filePath)
                .SetOutput(tempPath);

            conversion.Start().Wait();

            if (!File.Exists(tempPath)) return null;

            var result = File.ReadAllBytes(tempPath);
            File.Delete(tempPath);
            return result;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка генерации превью видео: {ex.Message}");
            return null;
        }
    }

    private byte[]? GenerateAppIcon(string filePath)
    {
        try
        {
            var icon = Icon.ExtractAssociatedIcon(filePath);
            if (icon == null) return null;

            using var bitmap = icon.ToBitmap();
            using var stream = new MemoryStream();
            bitmap.Save(stream, ImageFormat.Png);
            return stream.ToArray();
        }
        catch
        {
            return null;
        }
    }

    private byte[]? GenerateAudioCover(string filePath)
    {
        try
        {
            var file = TagLib.File.Create(filePath);
            var picture = file.Tag.FirstPicture;

            if (picture != null)
            {
                return picture.Data.Data;
            }

            return null;
        }
        catch
        {
            return null;
        }
    }
}