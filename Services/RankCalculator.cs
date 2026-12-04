using UrbanQuest.Models;

namespace UrbanQuest.Services;

public static class RankCalculator
{
    public static int TotalPoints(List<VisitEntry> entries)
    {
        var countedPlaceIds = new List<int>();
        int total = 0;

        foreach (var e in entries)
        {
            if (e.Place != null && !countedPlaceIds.Contains(e.PlaceId))
            {
                countedPlaceIds.Add(e.PlaceId);
                total += RarityInfo.Points(e.Place.Rarity);
            }
        }

        return total;
    }

    public static string RankName(int points)
    {
        if (points >= 350) return "Városlegenda";
        if (points >= 260) return "Világjáró II.";
        if (points >= 175) return "Világjáró I.";
        if (points >= 100) return "Felfedező III.";
        if (points >= 50) return "Felfedező II.";
        if (points >= 20) return "Felfedező I.";
        return "Újonc";
    }

    public static string NextRankText(int points)
    {
        if (points < 20) return $"Következő rang: Felfedező I. – még {20 - points} pont";
        if (points < 50) return $"Következő rang: Felfedező II. – még {50 - points} pont";
        if (points < 100) return $"Következő rang: Felfedező III. – még {100 - points} pont";
        if (points < 175) return $"Következő rang: Világjáró I. – még {175 - points} pont";
        if (points < 260) return $"Következő rang: Világjáró II. – még {260 - points} pont";
        if (points < 350) return $"Következő rang: Városlegenda – még {350 - points} pont";
        return "Elérted a legmagasabb rangot! 🏆";
    }
}
