using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.ObjectModel;
using UrbanQuest.Models;
using UrbanQuest.Services;

namespace UrbanQuest.ViewModels;

public partial class CollectionViewModel : ObservableObject
{
    private readonly DatabaseService _db;
    private List<VisitEntry> _all = new();

    public CollectionViewModel(DatabaseService db) => _db = db;

    public ObservableCollection<VisitEntry> Entries { get; } = new();

    [ObservableProperty] private VisitEntry? selectedEntry;

    [ObservableProperty] private int totalPoints;
    [ObservableProperty] private string rankName = string.Empty;
    [ObservableProperty] private string nextRankText = string.Empty;
    [ObservableProperty] private double progress;
    [ObservableProperty] private string collectedText = string.Empty;

    
    partial void OnSelectedEntryChanged(VisitEntry? value)
    {
        if (value is null) return;
        SelectedEntry = null; 
        _ = Shell.Current.GoToAsync($"stampdetail?id={value.Id}");
    }

    [RelayCommand]
    public async Task LoadAsync()
    {
        _all = await _db.GetEntriesAsync();
        int placeCount = (await _db.GetPlacesAsync()).Count;

        
        TotalPoints = RankCalculator.TotalPoints(_all);
        RankName = RankCalculator.RankName(TotalPoints);
        NextRankText = RankCalculator.NextRankText(TotalPoints);
        Progress = RankCalculator.Progress(TotalPoints);
        CollectedText = $"{_all.Select(e => e.PlaceId).Distinct().Count()} / {placeCount} pecsét összegyűjtve";

        Entries.Clear();
        foreach (var e in _all.OrderByDescending(e => e.VisitedAt))
            Entries.Add(e);
    }

}