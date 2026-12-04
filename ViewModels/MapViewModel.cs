using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using UrbanQuest.Models;
using UrbanQuest.Services;

namespace UrbanQuest.ViewModels;

public partial class MapViewModel : ObservableObject
{
    private readonly DatabaseService _db;

    public MapViewModel(DatabaseService db) => _db = db;

    public ObservableCollection<Place> Places { get; } = new();

    [ObservableProperty]
    private Location? userLocation;

    [ObservableProperty]
    private bool isShowingUser;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasSelection))]
    [NotifyCanExecuteChangedFor(nameof(NavigateCommand))]
    private Place? selectedPlace;

    [ObservableProperty]
    private string statusText = "Pozíció lekérdezése…";

    public bool HasSelection => SelectedPlace != null;

    [RelayCommand]
    public async Task LoadAsync()
    {
        await UpdateLocationAsync();

        var selectedId = SelectedPlace?.Id;
        var places = await _db.GetPlacesAsync();

        foreach (var p in places)
        {
            p.DistanceKm = UserLocation == null
                ? null
                : Location.CalculateDistance(UserLocation, p.Location, DistanceUnits.Kilometers);
        }

        places.Sort((a, b) =>
            (a.DistanceKm ?? double.MaxValue).CompareTo(b.DistanceKm ?? double.MaxValue));

        Places.Clear();
        foreach (var p in places)
            Places.Add(p);

        SelectedPlace = Places.FirstOrDefault(p => p.Id == selectedId);
    }

    private async Task UpdateLocationAsync()
    {
        try
        {
            var status = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();
            if (status != PermissionStatus.Granted)
            {
                StatusText = "A helyhozzáférés nincs engedélyezve.";
                return;
            }

            IsShowingUser = true;

            var request = new GeolocationRequest(GeolocationAccuracy.Medium, TimeSpan.FromSeconds(10));
            UserLocation = await Geolocation.Default.GetLocationAsync(request)
                           ?? await Geolocation.Default.GetLastKnownLocationAsync();

            StatusText = UserLocation == null
                ? "A pozíció nem határozható meg."
                : $"Pozíciód: {UserLocation.Latitude:0.0000}, {UserLocation.Longitude:0.0000}";
        }
        catch (Exception ex)
        {
            StatusText = $"Helymeghatározási hiba: {ex.Message}";
        }
    }

    [RelayCommand(CanExecute = nameof(CanNavigate))]
    private async Task NavigateAsync()
    {
        if (SelectedPlace == null) return;
        try
        {
            var options = new MapLaunchOptions
            {
                Name = SelectedPlace.Name,
                NavigationMode = NavigationMode.Walking
            };

            await Microsoft.Maui.ApplicationModel.Map.Default.OpenAsync(SelectedPlace.Location, options);
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Hiba", $"Nem sikerült megnyitni a térképet: {ex.Message}", "OK");
        }
    }

    private bool CanNavigate() => SelectedPlace != null;
}
