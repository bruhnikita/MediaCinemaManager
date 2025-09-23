using MediaCinemaManager.Database.Entities;

public interface IAudioRepository
{
    Task<AudioEntity?> GetByFilePathAsync(string filePath);
    Task AddAsync(AudioEntity audio);
    Task UpdateAsync(AudioEntity audio);
    Task RemoveAsync(AudioEntity audio);
    Task<List<AudioEntity>> GetAllAsync();
    Task<List<AudioEntity>> SearchAsync(string query);
}