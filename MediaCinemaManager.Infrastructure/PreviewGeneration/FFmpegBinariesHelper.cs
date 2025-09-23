// Infrastructure/PreviewGeneration/FFmpegBinariesHelper.cs
using FFmpeg.AutoGen;
using System;
using System.IO;

namespace MediaCinemaManager.Infrastructure.PreviewGeneration;

public static class FFmpegBinariesHelper
{
    public static void RegisterFFmpegBinaries()
    {
        var current = Environment.CurrentDirectory;
        FFmpeg.RootPath = current; 
    }
}