using MediaCinemaManager.Shared.Enums;
using MediaCinemaManager.Shared.Models.Base;

namespace MediaCinemaManager.Shared.Models;

public class Photo : MediaItemBase
{
    public int Width { get; set; }

    public int Height { get; set; }

    public DateTime? TakenDate { get; set; } 

    public override MediaType Type => MediaType.Photo;
}