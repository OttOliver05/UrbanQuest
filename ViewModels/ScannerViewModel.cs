using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using UrbanQuest.Models;
using UrbanQuest.Services;

namespace UrbanQuest.ViewModels;

public partial class ScannerViewModel : ObservableObject
{
    private readonly DatabaseService _db;
    private readonly PhotoService _photos;

    public ScannerViewModel(DatabaseService db, PhotoService photos)
    {
        _db = db;
        _photos = photos;

        WeakReferenceMessenger.Default.Register<string>(this, (recipient, message) =>
        {
            MainThread.BeginInvokeOnMainThread(async () =>
            {
                Token = message;
                await UnlockAsync();
            });
        });
    }

    [RelayCommand]
    private Task ScanQrAsync() => Shell.Current.GoToAsync("qrscan");

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(UnlockCommand))]
    private string token = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsUnlocked))]
    [NotifyCanExecuteChangedFor(nameof(SaveStampCommand))]
    private Place? unlockedPlace;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasPhoto))]
    private string photoPath = string.Empty;

    [ObservableProperty]
    private string userNote = string.Empty;

    [ObservableProperty]
    private double rating = 5;

    [ObservableProperty]
    private string infoText = string.Empty;

    public bool IsUnlocked => UnlockedPlace != null;
    public bool HasPhoto => !string.IsNullOrWhiteSpace(PhotoPath);

    [RelayCommand(CanExecute = nameof(CanUnlock))]
    private async Task UnlockAsync()
    {
        var place = await _db.GetPlaceByTokenAsync(Token);
        if (place == null)
        {
            await Shell.Current.DisplayAlert("Érvénytelen kód", "Ehhez a kódhoz nem tartozik látványosság.", "OK");
            return;
        }

        UnlockedPlace = place;

        bool already = await _db.HasVisitedAsync(place.Id);
        InfoText = already
            ? "Ezt a pecsétet már megszerezted – új naplóbejegyzés készül, de pont nem jár érte újra."
            : $"Új pecsét! +{RarityInfo.Points(place.Rarity)} pont";

        try
        {
            var loc = await Geolocation.Default.GetLastKnownLocationAsync();
            if (loc != null)
            {
                var km = Location.CalculateDistance(loc, place.Location, DistanceUnits.Kilometers);
                InfoText += $"\nTávolságod a helyszíntől: {km:0.00} km";
            }
        }
        catch { /* a távolság csak kiegészítő infó */ }
    }

    private bool CanUnlock() => !string.IsNullOrWhiteSpace(Token);

    [RelayCommand]
    private async Task TakePhotoAsync()
    {
        try
        {
            var path = await _photos.CapturePhotoAsync();
            if (path != null)
                PhotoPath = path;
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Kamera", ex.Message, "OK");
        }
    }

    [RelayCommand(CanExecute = nameof(CanSave))]
    private async Task SaveStampAsync()
    {
        var entry = new VisitEntry
        {
            PlaceId = UnlockedPlace!.Id,
            VisitedAt = DateTime.Now,
            UserNote = UserNote.Trim(),
            Rating = (int)Math.Round(Rating),
            PhotoPath = PhotoPath
        };

        int id = await _db.InsertEntryAsync(entry);
        Reset();

        await Shell.Current.GoToAsync($"//collection/stampdetail?id={id}");
    }

    private bool CanSave() => UnlockedPlace != null;

    [RelayCommand]
    private void Cancel()
    {
        Reset();
    }

    private void Reset()
    {
        Token = string.Empty;
        UnlockedPlace = null;
        PhotoPath = string.Empty;
        UserNote = string.Empty;
        Rating = 5;
        InfoText = string.Empty;
    }
}
