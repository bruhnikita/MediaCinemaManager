using MediaCinemaManager.Shared.Enums;
using MediaCinemaManager.Shared.Models.Base;

namespace MediaCinemaManager.Shared.Models;

public class Audio : MediaItemBase
{
    public TimeSpan? Duration { get; set; }

    public string? Artist { get; set; }

    public string? Album { get; set; }

    public override MediaType Type => MediaType.Audio;
}