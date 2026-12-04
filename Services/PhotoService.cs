namespace UrbanQuest.Services;

public class PhotoService
{
    public async Task<string?> CapturePhotoAsync()
    {
        if (!MediaPicker.Default.IsCaptureSupported)
            throw new Exception("Ez az eszköz nem támogatja a fotókészítést.");

        var status = await Permissions.RequestAsync<Permissions.Camera>();
        if (status != PermissionStatus.Granted)
            throw new Exception("A kamera használata nincs engedélyezve.");

        var file = await MediaPicker.Default.CapturePhotoAsync();
        if (file == null) return null;

        string target = Path.Combine(
            FileSystem.Current.AppDataDirectory,
            $"{DateTime.Now.Ticks}_{file.FileName}");

        using var source = await file.OpenReadAsync();
        using var dest = File.OpenWrite(target);
        await source.CopyToAsync(dest);
        return target;
    }
}
