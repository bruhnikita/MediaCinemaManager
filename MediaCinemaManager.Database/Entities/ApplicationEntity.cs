using MediaCinemaManager.Shared.Enums;

namespace MediaCinemaManager.Database.Entities;

public class ApplicationEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public long SizeBytes { get; set; }
    public DateTime DateModified { get; set; }
    public string? Description { get; set; }
    public byte[]? Preview { get; set; }

    public string? Version { get; set; }
    public string? Publisher { get; set; }

    public MediaType Type => MediaType.Application;

    public List<ApplicationTagEntity> ApplicationTags { get; set; } = new();
    [System.ComponentModel.DataAnnotations.Schema.NotMapped]
    public List<string> Tags => ApplicationTags.Select(at => at.Tag.Name).ToList();
}