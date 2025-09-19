using MediaCinemaManager.Shared.Enums;
using MediaCinemaManager.Shared.Models.Base;

namespace MediaCinemaManager.Shared.Models;

public class ApplicationItem : MediaItemBase
{
    public string? Version { get; set; }

    public string? Publisher { get; set; }

    public override MediaType Type => MediaType.Application;
}