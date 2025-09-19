// Database/Entities/AudioTagEntity.cs
namespace MediaCinemaManager.Database.Entities;

public class AudioTagEntity
{
    public int AudioId { get; set; }
    public AudioEntity Audio { get; set; } = null!;

    public int TagId { get; set; }
    public TagEntity Tag { get; set; } = null!;
}