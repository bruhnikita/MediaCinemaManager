// Database/Entities/AudioTagEntity.cs
namespace MediaCinemaManager.Database.Entities;

public class PhotoTagEntity
{
    public int PhotoId { get; set; }
    public PhotoEntity Photo { get; set; } = null!;

    public int TagId { get; set; }
    public TagEntity Tag { get; set; } = null!;
}