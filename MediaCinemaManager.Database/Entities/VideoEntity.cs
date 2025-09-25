using MediaCinemaManager.Shared.Enums;

namespace MediaCinemaManager.Database.Entities;

public class VideoEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public long SizeBytes { get; set; }
    public DateTime DateModified { get; set; }
    public string? Description { get; set; }
    public byte[]? Preview { get; set; }

    public TimeSpan? Duration { get; set; }
    public string? Resolution { get; set; }

    public MediaType Type => MediaType.Video; 

    public List<VideoTagEntity> VideoTags { get; set; } = new();
    [System.ComponentModel.DataAnnotations.Schema.NotMapped]
    public List<string> Tags => VideoTags.Select(vt => vt.Tag.Name).ToList();
}