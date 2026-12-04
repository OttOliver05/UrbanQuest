using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using UrbanQuest.Models;
using UrbanQuest.Services;

namespace UrbanQuest.ViewModels;

public partial class CollectionViewModel : ObservableObject
{
    private readonly DatabaseService _db;

    public CollectionViewModel(DatabaseService db) => _db = db;

    public ObservableCollection<VisitEntry> Entries { get; } = new();

    [ObservableProperty] private VisitEntry? selectedEntry;

    [ObservableProperty] private int totalPoints;
    [ObservableProperty] private string rankName = string.Empty;
    [ObservableProperty] private string nextRankText = string.Empty;
    [ObservableProperty] private string collectedText = string.Empty;
    [ObservableProperty] private bool isEmpty;

    partial void OnSelectedEntryChanged(VisitEntry? value)
    {
        if (value == null) return;
        SelectedEntry = null;
        _ = Shell.Current.GoToAsync($"stampdetail?id={value.Id}");
    }

    [RelayCommand]
    public async Task LoadAsync()
    {
        var entries = await _db.GetEntriesAsync();
        int placeCount = (await _db.GetPlacesAsync()).Count;

        var uniquePlaceIds = new List<int>();
        foreach (var e in entries)
        {
            if (!uniquePlaceIds.Contains(e.PlaceId))
                uniquePlaceIds.Add(e.PlaceId);
        }

        TotalPoints = RankCalculator.TotalPoints(entries);
        RankName = RankCalculator.RankName(TotalPoints);
        NextRankText = RankCalculator.NextRankText(TotalPoints);
        CollectedText = $"{uniquePlaceIds.Count} / {placeCount} pecsét összegyűjtve";

        Entries.Clear();
        foreach (var e in entries)
            Entries.Add(e);

        IsEmpty = Entries.Count == 0;
    }
}
