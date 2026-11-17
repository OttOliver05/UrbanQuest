namespace UrbanQuest.Services;

public class PhotoService
{
    private static string PhotoDir => Path.Combine(FileSystem.Current.AppDataDirectory, "photos");

    
    public async Task<string?> CapturePhotoAsync()
    {
        if (!MediaPicker.Default.IsCaptureSupported)
            throw new InvalidOperationException("Ez az eszköz nem támogatja a fotókészítést.");

        var status = await Permissions.RequestAsync<Permissions.Camera>();
        if (status != PermissionStatus.Granted)
            throw new PermissionException("A kamera használata nincs engedélyezve.");

        var file = await MediaPicker.Default.CapturePhotoAsync();
        return await SaveToAppDataAsync(file);
    }

    public void DeletePhoto(string? path)
    {
        if (!string.IsNullOrWhiteSpace(path) && File.Exists(path))
            File.Delete(path);
    }

    private static async Task<string?> SaveToAppDataAsync(FileResult? file)
    {
        if (file is null) return null;

        Directory.CreateDirectory(PhotoDir);
        var ext = Path.GetExtension(file.FileName);
        if (string.IsNullOrEmpty(ext)) ext = ".jpg";
        var target = Path.Combine(PhotoDir, $"{Guid.NewGuid()}{ext}");

        using var source = await file.OpenReadAsync();
        using var dest = File.OpenWrite(target);
        await source.CopyToAsync(dest);
        return target;
    }
}