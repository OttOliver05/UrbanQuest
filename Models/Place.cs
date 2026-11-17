using SQLite;

namespace UrbanQuest.Models;

[Table("Place")]
public class Place
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public double Latitude { get; set; }
    public double Longitude { get; set; }

    
    public string Rarity { get; set; } = "Common";

    [Unique]
    public string QrCodeToken { get; set; } = string.Empty;

    
    [Ignore]
    public Location Location => new(Latitude, Longitude);

    [Ignore]
    public double? DistanceKm { get; set; }

    [Ignore]
    public string DistanceText => DistanceKm is null
        ? "Távolság: ismeretlen"
        : $"Távolság: {DistanceKm:0.00} km";

    
    public override string ToString() => Name;
}