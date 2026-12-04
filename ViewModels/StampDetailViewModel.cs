using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using UrbanQuest.Models;
using UrbanQuest.Services;

namespace UrbanQuest.ViewModels;

[QueryProperty(nameof(VisitId), "id")]
public partial class StampDetailViewModel : ObservableObject
{
    private readonly DatabaseService _db;
    private readonly PhotoService _photos;
    private VisitEntry? _entry;

    public StampDetailViewModel(DatabaseService db, PhotoService photos)
    {
        _db = db;
        _photos = photos;
    }

    [ObservableProperty] private int visitId;
    [ObservableProperty] private string placeName = string.Empty;
    [ObservableProperty] private string placeDescription = string.Empty;
    [ObservableProperty] private string rarity = "Common";
    [ObservableProperty] private DateTime visitedAt = DateTime.Today;
    [ObservableProperty] private string userNote = string.Empty;
    [ObservableProperty] private double rating = 5;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasPhoto))]
    [NotifyPropertyChangedFor(nameof(HasNoPhoto))]
    private string photoPath = string.Empty;

    public bool HasPhoto => !string.IsNullOrWhiteSpace(PhotoPath);
    public bool HasNoPhoto => !HasPhoto;

    partial void OnVisitIdChanged(int value) => _ = LoadAsync(value);

    private async Task LoadAsync(int id)
    {
        try
        {
            _entry = await _db.GetEntryAsync(id);
            if (_entry == null)
            {
                await Shell.Current.DisplayAlert("Hiba", "A bejegyzés nem található.", "OK");
                await Shell.Current.GoToAsync("..");
                return;
            }

            PlaceName = _entry.Place?.Name ?? "Ismeretlen helyszín";
            PlaceDescription = _entry.Place?.Description ?? string.Empty;
            Rarity = _entry.Place?.Rarity ?? "Common";
            VisitedAt = _entry.VisitedAt;
            UserNote = _entry.UserNote;
            Rating = _entry.Rating;
            PhotoPath = _entry.PhotoPath;
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Hiba", ex.Message, "OK");
        }
    }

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

    [RelayCommand]
    private void RemovePhoto() => PhotoPath = string.Empty;

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (_entry == null) return;

        _entry.UserNote = UserNote.Trim();
        _entry.Rating = (int)Math.Round(Rating);
        _entry.PhotoPath = PhotoPath;

        await _db.UpdateEntryAsync(_entry);

        await Shell.Current.DisplayAlert("Mentve", "A naplóbejegyzés frissült.", "OK");
        await Shell.Current.GoToAsync("..");
    }

    [RelayCommand]
    private async Task DeleteAsync()
    {
        if (_entry == null) return;

        bool confirm = await Shell.Current.DisplayAlert(
            "Pecsét törlése",
            $"Biztosan törlöd a(z) „{PlaceName}” naplóbejegyzést? A művelet nem vonható vissza.",
            "Törlés", "Mégse");
        if (!confirm) return;

        await _db.DeleteEntryAsync(_entry);
        await Shell.Current.GoToAsync("..");
    }

    [RelayCommand]
    private async Task ShareAsync()
    {
        int rounded = (int)Math.Round(Rating);
        var text = $"Megszereztem a(z) {PlaceName} pecsétet ({Rarity}) az UrbanQuestben! " +
                   $"{rounded}/5 ★\n{UserNote}";

        if (HasPhoto && File.Exists(PhotoPath))
        {
            await Share.Default.RequestAsync(new ShareFileRequest
            {
                Title = text,
                File = new ShareFile(PhotoPath)
            });
        }
        else
        {
            await Share.Default.RequestAsync(new ShareTextRequest
            {
                Title = "UrbanQuest pecsét",
                Text = text
            });
        }
    }
}
