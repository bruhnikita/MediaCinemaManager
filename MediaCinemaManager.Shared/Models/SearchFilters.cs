using MediaCinemaManager.Shared.Enums;

namespace MediaCinemaManager.Shared.Models;

public class SearchFilters
{
    public string? Query { get; set; }
    public bool IncludeVideos { get; set; } = true;
    public bool IncludeAudios { get; set; } = true;
    public bool IncludePhotos { get; set; } = true;
    public bool IncludeApplications { get; set; } = true;
    public List<string> Tags { get; set; } = new();
    public long? MinSizeBytes { get; set; }
    public long? MaxSizeBytes { get; set; }
    public TimeSpan? MinDuration { get; set; }
    public TimeSpan? MaxDuration { get; set; }
    public DateTime? MinDateModified { get; set; }
    public DateTime? MaxDateModified { get; set; }
    public SortField SortBy { get; set; } = SortField.DateModified;
    public bool SortDesc { get; set; } = true;
}

