// Infrastructure/PreviewGeneration/FFMpegContext.cs
using FFmpeg.AutoGen;

namespace MediaCinemaManager.Infrastructure.PreviewGeneration;

public static class FFMpegContext
{
    static FFMpegContext()
    {
        FFmpegBinariesHelper.RegisterFFmpegBinaries();
    }

    public static FFmpeg GetFFMpeg()
    {
        return new FFmpeg();
    }
}