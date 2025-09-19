// Database/Context/MediaDbContext.cs
using MediaCinemaManager.Database.Entities;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace MediaCinemaManager.Database.Context;

public class MediaDbContext : DbContext
{
    public DbSet<VideoEntity> Videos { get; set; }
    public DbSet<AudioEntity> Audios { get; set; }
    public DbSet<PhotoEntity> Photos { get; set; }
    public DbSet<ApplicationEntity> Applications { get; set; }
    public DbSet<TagEntity> Tags { get; set; }

    // Связи многие-ко-многим
    public DbSet<VideoTagEntity> VideoTags { get; set; }
    public DbSet<AudioTagEntity> AudioTags { get; set; }
    public DbSet<PhotoTagEntity> PhotoTags { get; set; }
    public DbSet<ApplicationTagEntity> ApplicationTags { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data Source=media.db");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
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