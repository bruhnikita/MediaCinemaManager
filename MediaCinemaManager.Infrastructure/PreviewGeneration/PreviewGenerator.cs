// Infrastructure/PreviewGeneration/PreviewGenerator.cs
using MediaCinemaManager.Shared.Models;
using SkiaSharp;
using System.Drawing;           
using System.Drawing.Imaging;   
using System.IO;
using System.Linq;              
using System.Threading.Tasks;
using TagLib;

namespace MediaCinemaManager.Infrastructure.PreviewGeneration;

public class PreviewGenerator
{
    private const int PreviewWidth = 200;
    private const int PreviewHeight = 150;

    public async Task<byte[]?> GeneratePreviewAsync(string filePath)
    {
        return await Task.Run(() => GeneratePreview(filePath));
    }

    private byte[]? GeneratePreview(string filePath)
    {
        var ext = Path.GetExtension(filePath).ToLowerInvariant();

        return ext switch
        {
            ".jpg" or ".jpeg" or ".png" or ".bmp" or ".webp" => GenerateImagePreview(filePath),
            ".mp4" or ".mkv" or ".avi" or ".mov" or ".wmv" => GenerateVideoPreview(filePath),
            ".exe" or ".msi" => GenerateAppIcon(filePath),
            ".mp3" or ".flac" or ".wav" => GenerateAudioCover(filePath),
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
            var args = $"-i \"{filePath}\" -ss 00:00:01 -vframes 1 \"{tempPath}\"";

            using var process = new System.Diagnostics.Process
            {
                StartInfo = new System.Diagnostics.ProcessStartInfo
                {
                    FileName = "ffmpeg.exe",
                    Arguments = args,
                    UseShellExecute = false,
                    CreateNoWindow = true
                }
            };

            process.Start();
            process.WaitForExit();

            if (!System.IO.File.Exists(tempPath)) return null;

            var result = System.IO.File.ReadAllBytes(tempPath);
            System.IO.File.Delete(tempPath);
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
            using var file = TagLib.File.Create(filePath);
            var picture = file.Tag?.Pictures?.FirstOrDefault(); // ← ИСПРАВЛЕНО

            return picture?.Data.Data;
        }
        catch
        {
            return null;
        }
    }
}