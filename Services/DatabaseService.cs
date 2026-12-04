using System.Text.Json;
using SQLite;
using UrbanQuest.Models;

namespace UrbanQuest.Services;

public class DatabaseService
{
    private const SQLiteOpenFlags Flags =
        SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create;

    private readonly string _dbPath =
        Path.Combine(FileSystem.Current.AppDataDirectory, "urbanquest.db3");

    private readonly SQLiteAsyncConnection _db;
    private bool _seeded;

    public DatabaseService()
    {
        _db = new SQLiteAsyncConnection(_dbPath, Flags);
        _db.CreateTableAsync<Place>().Wait();
        _db.CreateTableAsync<VisitEntry>().Wait();
    }

    private async Task EnsureSeededAsync()
    {
        if (_seeded) return;

        var existing = await _db.Table<Place>().ToListAsync();
        if (existing.Count == 0)
        {
            using var stream = await FileSystem.Current.OpenAppPackageFileAsync("places.json");
            using var reader = new StreamReader(stream);
            var json = await reader.ReadToEndAsync();
            var places = JsonSerializer.Deserialize<List<Place>>(json) ?? new List<Place>();
            foreach (var place in places)
                await _db.InsertAsync(place);
        }

        _seeded = true;
    }

    public async Task<List<Place>> GetPlacesAsync()
    {
        await EnsureSeededAsync();
        var list = await _db.Table<Place>().ToListAsync();
        list.Sort((a, b) => string.Compare(a.Name, b.Name, StringComparison.CurrentCulture));
        return list;
    }

    public async Task<Place?> GetPlaceByTokenAsync(string token)
    {
        await EnsureSeededAsync();
        var t = token.Trim().ToUpper();
        return await _db.Table<Place>().Where(p => p.QrCodeToken == t).FirstOrDefaultAsync();
    }

    public async Task<List<VisitEntry>> GetEntriesAsync()
    {
        await EnsureSeededAsync();
        var entries = await _db.Table<VisitEntry>().ToListAsync();
        var places = await _db.Table<Place>().ToListAsync();

        foreach (var e in entries)
            e.Place = places.FirstOrDefault(p => p.Id == e.PlaceId);

        entries.Sort((a, b) => b.VisitedAt.CompareTo(a.VisitedAt));
        return entries;
    }

    public async Task<VisitEntry?> GetEntryAsync(int id)
    {
        await EnsureSeededAsync();
        var entry = await _db.Table<VisitEntry>().Where(e => e.Id == id).FirstOrDefaultAsync();
        if (entry != null)
            entry.Place = await _db.Table<Place>().Where(p => p.Id == entry.PlaceId).FirstOrDefaultAsync();
        return entry;
    }

    public async Task<bool> HasVisitedAsync(int placeId)
    {
        await EnsureSeededAsync();
        var entry = await _db.Table<VisitEntry>().Where(e => e.PlaceId == placeId).FirstOrDefaultAsync();
        return entry != null;
    }

    public async Task<int> InsertEntryAsync(VisitEntry entry)
    {
        await EnsureSeededAsync();
        await _db.InsertAsync(entry);
        return entry.Id;
    }

    public async Task UpdateEntryAsync(VisitEntry entry)
    {
        await EnsureSeededAsync();
        await _db.UpdateAsync(entry);
    }

    public async Task DeleteEntryAsync(VisitEntry entry)
    {
        await EnsureSeededAsync();
        await _db.DeleteAsync(entry);
    }
}
