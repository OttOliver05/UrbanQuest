using System.Text.Json;
using SQLite;
using UrbanQuest.Models;

namespace UrbanQuest.Services;

public class DatabaseService
{
    private const string DbFileName = "urbanquest.db3";

    private const SQLiteOpenFlags Flags =
        SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create | SQLiteOpenFlags.SharedCache;

    private static string DbPath => Path.Combine(FileSystem.Current.AppDataDirectory, DbFileName);

    private SQLiteAsyncConnection? _db;
    private readonly SemaphoreSlim _initLock = new(1, 1);

    
    private async Task InitAsync()
    {
        if (_db is not null) return;

        await _initLock.WaitAsync();
        try
        {
            if (_db is not null) return;

            var db = new SQLiteAsyncConnection(DbPath, Flags);
            await db.CreateTableAsync<Place>();
            await db.CreateTableAsync<VisitEntry>();

            
            if (await db.Table<Place>().CountAsync() == 0)
            {
                using var stream = await FileSystem.Current.OpenAppPackageFileAsync("places.json");
                var places = await JsonSerializer.DeserializeAsync<List<Place>>(
                    stream, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new();
                await db.InsertAllAsync(places);
            }

            _db = db;
        }
        finally
        {
            _initLock.Release();
        }
    }

    
    public async Task<List<Place>> GetPlacesAsync()
    {
        await InitAsync();
        return await _db!.Table<Place>().OrderBy(p => p.Name).ToListAsync();
    }

    public async Task<Place?> GetPlaceByTokenAsync(string token)
    {
        await InitAsync();
        var t = token.Trim().ToUpperInvariant();
        return await _db!.Table<Place>().Where(p => p.QrCodeToken == t).FirstOrDefaultAsync();
    }

    
    public async Task<List<VisitEntry>> GetEntriesAsync()
    {
        await InitAsync();
        var entries = await _db!.Table<VisitEntry>().OrderByDescending(e => e.VisitedAt).ToListAsync();
        var places = (await _db.Table<Place>().ToListAsync()).ToDictionary(p => p.Id);
        foreach (var e in entries)
            e.Place = places.GetValueOrDefault(e.PlaceId);
        return entries;
    }

    public async Task<VisitEntry?> GetEntryAsync(int id)
    {
        await InitAsync();
        var entry = await _db!.FindAsync<VisitEntry>(id);
        if (entry is not null)
            entry.Place = await _db.FindAsync<Place>(entry.PlaceId);
        return entry;
    }

    public async Task<bool> HasVisitedAsync(int placeId)
    {
        await InitAsync();
        return await _db!.Table<VisitEntry>().Where(e => e.PlaceId == placeId).CountAsync() > 0;
    }

    public async Task<int> InsertEntryAsync(VisitEntry entry)   
    {
        await InitAsync();
        await _db!.InsertAsync(entry);   
        return entry.Id;
    }

    public async Task UpdateEntryAsync(VisitEntry entry)        
    {
        await InitAsync();
        await _db!.UpdateAsync(entry);
    }

    public async Task DeleteEntryAsync(VisitEntry entry)        
    {
        await InitAsync();
        await _db!.DeleteAsync(entry);
    }
}