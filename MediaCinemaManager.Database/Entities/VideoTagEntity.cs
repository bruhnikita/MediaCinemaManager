// Database/Entities/VideoTagEntity.cs
namespace MediaCinemaManager.Database.Entities;

public class VideoTagEntity
{
    public int VideoId { get; set; }
    public VideoEntity Video { get; set; } = null!;

    public int TagId { get; set; }
    public TagEntity Tag { get; set; } = null!;
}