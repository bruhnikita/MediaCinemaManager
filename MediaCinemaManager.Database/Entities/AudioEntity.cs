// Database/Entities/AudioEntity.cs
using MediaCinemaManager.Shared.Enums;

namespace MediaCinemaManager.Database.Entities;

public class AudioEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public long SizeBytes { get; set; }
    public DateTime DateModified { get; set; }
    public string? Description { get; set; }
    public byte[]? Preview { get; set; }

    public TimeSpan? Duration { get; set; }
    public string? Artist { get; set; }
    public string? Album { get; set; }

    public MediaType Type => MediaType.Audio;

    public List<AudioTagEntity> AudioTags { get; set; } = new();
    [System.ComponentModel.DataAnnotations.Schema.NotMapped]
    public List<string> Tags => AudioTags.Select(at => at.Tag.Name).ToList();
}