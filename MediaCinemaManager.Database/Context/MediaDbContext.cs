// Database/Context/MediaDbContext.cs
using MediaCinemaManager.Database.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace MediaCinemaManager.Database.Context;

public class MediaDbContext : DbContext
{
    private readonly string _dbPath;
    private readonly string _databaseType;
    private readonly string? _connectionString;

    /// <summary>
    /// Конструктор для локальной SQLite БД
    /// </summary>
    public MediaDbContext(string dbPath)
    {
        _dbPath = dbPath;
        _databaseType = "Local";
        _connectionString = null;
    }

    /// <summary>
    /// Конструктор для серверной БД
    /// </summary>
    public MediaDbContext(string databaseType, string connectionString)
    {
        _dbPath = "";
        _databaseType = databaseType;
        _connectionString = connectionString;
    }

    // For design-time factory support
    public MediaDbContext(DbContextOptions<MediaDbContext> options) : base(options)
    {
        _dbPath = "";
        _databaseType = "Local";
        _connectionString = null;
    }

    public DbSet<VideoEntity> Videos { get; set; }
    public DbSet<AudioEntity> Audios { get; set; }
    public DbSet<PhotoEntity> Photos { get; set; }
    public DbSet<ApplicationEntity> Applications { get; set; }
    public DbSet<TagEntity> Tags { get; set; }

    public DbSet<VideoTagEntity> VideoTags { get; set; }
    public DbSet<AudioTagEntity> AudioTags { get; set; }
    public DbSet<PhotoTagEntity> PhotoTags { get; set; }
    public DbSet<ApplicationTagEntity> ApplicationTags { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            if (_databaseType == "Server" && !string.IsNullOrWhiteSpace(_connectionString))
            {
                // SQL Server
                optionsBuilder.UseSqlServer(_connectionString);
            }
            else if (_databaseType == "PostgreSQL" && !string.IsNullOrWhiteSpace(_connectionString))
            {
                // PostgreSQL
                optionsBuilder.UseNpgsql(_connectionString);
            }
            else if (!string.IsNullOrWhiteSpace(_dbPath))
            {
                // Локальная SQLite БД
                optionsBuilder.UseSqlite($"Data Source={_dbPath}");
            }
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Indexes and constraints
        modelBuilder.Entity<TagEntity>()
            .HasIndex(t => t.Name)
            .IsUnique();

        modelBuilder.Entity<VideoEntity>()
            .HasIndex(v => v.FilePath)
            .IsUnique();
        modelBuilder.Entity<AudioEntity>()
            .HasIndex(a => a.FilePath)
            .IsUnique();
        modelBuilder.Entity<PhotoEntity>()
            .HasIndex(p => p.FilePath)
            .IsUnique();
        modelBuilder.Entity<ApplicationEntity>()
            .HasIndex(a => a.FilePath)
            .IsUnique();

        modelBuilder.Entity<VideoTagEntity>()
            .HasKey(vt => new { vt.VideoId, vt.TagId });

        modelBuilder.Entity<VideoTagEntity>()
            .HasOne(vt => vt.Video)
            .WithMany(v => v.VideoTags)
            .HasForeignKey(vt => vt.VideoId);

        modelBuilder.Entity<VideoTagEntity>()
            .HasOne(vt => vt.Tag)
            .WithMany()
            .HasForeignKey(vt => vt.TagId);

        modelBuilder.Entity<AudioTagEntity>()
            .HasKey(at => new { at.AudioId, at.TagId });

        modelBuilder.Entity<AudioTagEntity>()
            .HasOne(at => at.Audio)
            .WithMany(a => a.AudioTags)
            .HasForeignKey(at => at.AudioId);

        modelBuilder.Entity<AudioTagEntity>()
            .HasOne(at => at.Tag)
            .WithMany()
            .HasForeignKey(at => at.TagId);

        modelBuilder.Entity<PhotoTagEntity>()
            .HasKey(pt => new { pt.PhotoId, pt.TagId });

        modelBuilder.Entity<PhotoTagEntity>()
            .HasOne(pt => pt.Photo)
            .WithMany(p => p.PhotoTags)
            .HasForeignKey(pt => pt.PhotoId);

        modelBuilder.Entity<PhotoTagEntity>()
            .HasOne(pt => pt.Tag)
            .WithMany()
            .HasForeignKey(pt => pt.TagId);

        modelBuilder.Entity<ApplicationTagEntity>()
            .HasKey(at => new { at.ApplicationId, at.TagId });

        modelBuilder.Entity<ApplicationTagEntity>()
            .HasOne(at => at.Application)
            .WithMany(a => a.ApplicationTags)
            .HasForeignKey(at => at.ApplicationId);

        modelBuilder.Entity<ApplicationTagEntity>()
            .HasOne(at => at.Tag)
            .WithMany()
            .HasForeignKey(at => at.TagId);
    }
}

public class MediaDbContextFactory : IDesignTimeDbContextFactory<MediaDbContext>
{
    public MediaDbContext CreateDbContext(string[] args)
    {
        var baseDir = AppDomain.CurrentDomain.BaseDirectory;
        var dbPath = Path.Combine(baseDir, "media.db");
        var optionsBuilder = new DbContextOptionsBuilder<MediaDbContext>();
        optionsBuilder.UseSqlite($"Data Source={dbPath}");
        return new MediaDbContext(optionsBuilder.Options);
    }
}