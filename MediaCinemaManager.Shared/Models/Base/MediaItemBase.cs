// Shared/Models/Base/MediaItemBase.cs
using MediaCinemaManager.Shared.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace MediaCinemaManager.Shared.Models.Base;

public abstract class MediaItemBase
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string FilePath { get; set; } = string.Empty;

    public long SizeBytes { get; set; }

    public DateTime DateModified { get; set; }

    public string? Description { get; set; }

    public byte[]? Preview { get; set; }

    public List<string> Tags { get; set; } = new();

    public abstract MediaType Type { get; }
}