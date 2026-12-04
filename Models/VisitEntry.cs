using SQLite;

namespace UrbanQuest.Models;

public class VisitEntry
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public int PlaceId { get; set; }
    public DateTime VisitedAt { get; set; }
    public string UserNote { get; set; } = string.Empty;
    public int Rating { get; set; } = 5;          // 1–5
    public string PhotoPath { get; set; } = string.Empty;

    [Ignore]
    public Place? Place { get; set; }
}
