using MediaCinemaManager.Shared.Enums;
using MediaCinemaManager.Shared.Models.Base;

namespace MediaCinemaManager.Shared.Models;

public class Video : MediaItemBase
{
    public TimeSpan? Duration { get; set; }

    public string? Resolution { get; set; } 

    public override MediaType Type => MediaType.Video;
}