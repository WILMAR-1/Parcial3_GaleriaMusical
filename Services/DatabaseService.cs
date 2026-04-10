using SQLite;
using Parcial3_GaleriaMusical.Models;

namespace Parcial3_GaleriaMusical.Services;

public class DatabaseService
{
    private readonly SQLiteAsyncConnection _database;

    public DatabaseService()
    {
        var dbPath = Path.Combine(FileSystem.AppDataDirectory, "galeria_musical.db3");
        _database = new SQLiteAsyncConnection(dbPath);
        _database.CreateTableAsync<Song>().Wait();
    }

    public async Task<List<Song>> GetSongsAsync()
    {
        return await _database.Table<Song>().ToListAsync();
    }

    public async Task<int> SaveSongAsync(Song song)
    {
        if (song.Id != 0)
            return await _database.UpdateAsync(song);
        else
            return await _database.InsertAsync(song);
    }

    public async Task<int> DeleteSongAsync(Song song)
    {
        return await _database.DeleteAsync(song);
    }
}
