// MediaCinemaManager.Database/MediaDbContextFactory.cs
using MediaCinemaManager.Database.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using System.IO;

namespace MediaCinemaManager.Database;

public class MediaDbContextFactory : IDesignTimeDbContextFactory<MediaDbContext>
{
    public MediaDbContext CreateDbContext(string[] args)
    {
        var outputPath = Path.GetFullPath(
            Path.Combine("..", "MediaCinemaManager.WPF", "bin", "Debug", "net8.0")
        );
        Directory.CreateDirectory(outputPath);
        var dbPath = Path.Combine(outputPath, "media.db");

        var optionsBuilder = new DbContextOptionsBuilder<MediaDbContext>();
        optionsBuilder.UseSqlite($"Data Source={dbPath}");
        return new MediaDbContext(optionsBuilder.Options);
    }
}