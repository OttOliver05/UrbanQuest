using SQLite;

namespace UrbanQuest.Models;

public class Place
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public string Rarity { get; set; } = "Common";
    public string QrCodeToken { get; set; } = string.Empty;

    [Ignore]
    public Location Location => new(Latitude, Longitude);

    [Ignore]
    public double? DistanceKm { get; set; }

    [Ignore]
    public string DistanceText
    {
        get
        {
            if (DistanceKm == null)
                return "Távolság: ismeretlen";
            return $"Távolság: {DistanceKm:0.00} km";
        }
    }

    public override string ToString() => Name;
}
