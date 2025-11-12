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
            ".gif" => GenerateGifPreview(filePath),
            ".mp4" or ".mkv" or ".avi" or ".mov" or ".wmv" or ".flv" => GenerateVideoPreview(filePath),
            ".exe" or ".msi" => GenerateAppIcon(filePath),
            ".mp3" or ".flac" or ".wav" or ".ogg" or ".m4a" or ".aac" or ".opus" or ".wma" => GenerateAudioCover(filePath),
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
            var resized = image.Resize(info, new SKSamplingOptions(SKFilterMode.Linear));
            if (resized == null) return null;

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

    private byte[]? GenerateGifPreview(string filePath)
    {
        try
        {
            // Для GIF используем первый кадр как превью (как статическое изображение)
            using var image = SKBitmap.Decode(filePath);
            if (image == null) return null;

            var info = new SKImageInfo(PreviewWidth, PreviewHeight);
            var resized = image.Resize(info, new SKSamplingOptions(SKFilterMode.Linear));
            if (resized == null) return null;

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
                    FileName = GetFfmpegPath(),
                    Arguments = args,
                    UseShellExecute = false,
                    CreateNoWindow = true
                }
            };

            process.Start();
            if (!process.WaitForExit(15000)) // 15s timeout
            {
                try { process.Kill(true); } catch { }
                return null;
            }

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

    private string GetFfmpegPath()
    {
        var baseDir = AppDomain.CurrentDomain.BaseDirectory;
        var candidate = Path.Combine(baseDir, "ffmpeg.exe");
        if (System.IO.File.Exists(candidate)) return candidate;
        return "ffmpeg.exe"; // fallback to PATH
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