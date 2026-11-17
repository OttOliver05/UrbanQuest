namespace UrbanQuest.Models;

public static class RarityInfo
{
    public static readonly string[] All = { "Common", "Rare", "Epic", "Legendary" };

    public static int Points(string? rarity) => rarity switch
    {
        "Rare" => 25,
        "Epic" => 50,
        "Legendary" => 100,
        _ => 10 
    };
}