using MediaCinemaManager.Shared.Enums;

namespace MediaCinemaManager.Database.Entities;

public class PhotoEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public long SizeBytes { get; set; }
    public DateTime DateModified { get; set; }
    public string? Description { get; set; }
    public byte[]? Preview { get; set; }

    public int Width { get; set; }
    public int Height { get; set; }
    public DateTime? TakenDate { get; set; }

    public MediaType Type => MediaType.Photo;

    public List<PhotoTagEntity> PhotoTags { get; set; } = new();
    [System.ComponentModel.DataAnnotations.Schema.NotMapped]
    public List<string> Tags => PhotoTags.Select(pt => pt.Tag.Name).ToList();
}