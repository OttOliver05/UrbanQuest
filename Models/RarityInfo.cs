namespace UrbanQuest.Models;

public static class RarityInfo
{
    public static int Points(string? rarity)
    {
        if (rarity == "Rare") return 25;
        if (rarity == "Epic") return 50;
        if (rarity == "Legendary") return 100;
        return 10;
    }
}
