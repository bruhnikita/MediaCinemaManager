using MediaCinemaManager.Database.Entities;

namespace MediaCinemaManager.Database.Entities;

public class ApplicationTagEntity
{
    public int ApplicationId { get; set; }
    public ApplicationEntity Application { get; set; } = null!;

    public int TagId { get; set; }
    public TagEntity Tag { get; set; } = null!;
}