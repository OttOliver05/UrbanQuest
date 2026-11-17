using UrbanQuest.Models;

namespace UrbanQuest.Services;

public static class RankCalculator
{
    
    private static readonly (int Min, string Name)[] Ranks =
    {
        (0,   "Újonc"),
        (20,  "Felfedező I."),
        (50,  "Felfedező II."),
        (100, "Felfedező III."),
        (175, "Világjáró I."),
        (260, "Világjáró II."),
        (350, "Városlegenda")
    };

    
    public static int TotalPoints(IEnumerable<VisitEntry> entries) =>
        entries.Where(e => e.Place is not null)
               .GroupBy(e => e.PlaceId)
               .Sum(g => RarityInfo.Points(g.First().Place!.Rarity));

    public static string RankName(int points) => Ranks.Last(r => points >= r.Min).Name;

    public static string NextRankText(int points)
    {
        var next = Ranks.FirstOrDefault(r => r.Min > points);
        return next.Name is null
            ? "Elérted a legmagasabb rangot! 🏆"
            : $"Következő rang: {next.Name} – még {next.Min - points} pont";
    }

    
    public static double Progress(int points)
    {
        var current = Ranks.Last(r => points >= r.Min);
        var next = Ranks.FirstOrDefault(r => r.Min > points);
        if (next.Name is null) return 1;
        return (double)(points - current.Min) / (next.Min - current.Min);
    }
}