namespace WardrobeBlazor.Models;

public enum ClothingCategory
{
    Hat,
    Top,
    Outerwear,
    Dress,
    Bottom,
    Shoes,
    Accessory
}

public class ClothingItem
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = "";
    public ClothingCategory Category { get; set; }
    /// <summary>Downscaled JPEG stored as a data URL so it survives reloads.</summary>
    public string ImageDataUrl { get; set; } = "";
    public DateTime AddedOn { get; set; } = DateTime.Now;
}

public class Outfit
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = "";
    /// <summary>One clothing item per category slot on the model.</summary>
    public Dictionary<ClothingCategory, Guid> Pieces { get; set; } = new();
}

public class ScheduledOutfit
{
    public DateOnly Date { get; set; }
    public Guid OutfitId { get; set; }
    public string? Note { get; set; }
}

public static class CategoryInfo
{
    public static readonly ClothingCategory[] All = Enum.GetValues<ClothingCategory>();

    public static string Icon(ClothingCategory c) => c switch
    {
        ClothingCategory.Hat => "🧢",
        ClothingCategory.Top => "👕",
        ClothingCategory.Outerwear => "🧥",
        ClothingCategory.Dress => "👗",
        ClothingCategory.Bottom => "👖",
        ClothingCategory.Shoes => "👟",
        ClothingCategory.Accessory => "👜",
        _ => "❔"
    };
}
