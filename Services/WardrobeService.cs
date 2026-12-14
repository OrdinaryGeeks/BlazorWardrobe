using System.Text.Json;
using Microsoft.JSInterop;
using WardrobeBlazor.Models;

namespace WardrobeBlazor.Services;

/// <summary>
/// Holds the closet, saved outfits and calendar, persisted to browser localStorage.
/// </summary>
public class WardrobeService(IJSRuntime js)
{
    private const string ItemsKey = "wardrobe.items";
    private const string OutfitsKey = "wardrobe.outfits";
    private const string ScheduleKey = "wardrobe.schedule";

    private bool _loaded;

    public List<ClothingItem> Items { get; private set; } = new();
    public List<Outfit> Outfits { get; private set; } = new();
    public List<ScheduledOutfit> Schedule { get; private set; } = new();

    public event Action? Changed;

    public async Task EnsureLoadedAsync()
    {
        if (_loaded) return;
        Items = await LoadAsync<List<ClothingItem>>(ItemsKey) ?? new();
        Outfits = await LoadAsync<List<Outfit>>(OutfitsKey) ?? new();
        Schedule = await LoadAsync<List<ScheduledOutfit>>(ScheduleKey) ?? new();
        _loaded = true;
    }

    public ClothingItem? GetItem(Guid id) => Items.FirstOrDefault(i => i.Id == id);
    public Outfit? GetOutfit(Guid id) => Outfits.FirstOrDefault(o => o.Id == id);
    public ScheduledOutfit? GetScheduled(DateOnly date) => Schedule.FirstOrDefault(s => s.Date == date);

    // ---- Clothing ----
    public async Task AddItemAsync(ClothingItem item)
    {
        Items.Add(item);
        await SaveAsync(ItemsKey, Items);
    }

    public async Task DeleteItemAsync(Guid id)
    {
        Items.RemoveAll(i => i.Id == id);
        foreach (var outfit in Outfits)
        {
            foreach (var slot in outfit.Pieces.Where(p => p.Value == id).Select(p => p.Key).ToList())
                outfit.Pieces.Remove(slot);
        }
        await SaveAsync(ItemsKey, Items);
        await SaveAsync(OutfitsKey, Outfits);
    }

    // ---- Outfits ----
    public async Task SaveOutfitAsync(Outfit outfit)
    {
        var index = Outfits.FindIndex(o => o.Id == outfit.Id);
        if (index >= 0) Outfits[index] = outfit; else Outfits.Add(outfit);
        await SaveAsync(OutfitsKey, Outfits);
    }

    public async Task DeleteOutfitAsync(Guid id)
    {
        Outfits.RemoveAll(o => o.Id == id);
        Schedule.RemoveAll(s => s.OutfitId == id);
        await SaveAsync(OutfitsKey, Outfits);
        await SaveAsync(ScheduleKey, Schedule);
    }

    // ---- Calendar ----
    public async Task ScheduleOutfitAsync(DateOnly date, Guid outfitId, string? note)
    {
        Schedule.RemoveAll(s => s.Date == date);
        Schedule.Add(new ScheduledOutfit { Date = date, OutfitId = outfitId, Note = note });
        await SaveAsync(ScheduleKey, Schedule);
    }

    public async Task UnscheduleAsync(DateOnly date)
    {
        Schedule.RemoveAll(s => s.Date == date);
        await SaveAsync(ScheduleKey, Schedule);
    }

    // ---- Storage ----
    private async Task<T?> LoadAsync<T>(string key)
    {
        try
        {
            var json = await js.InvokeAsync<string?>("localStorage.getItem", key);
            return string.IsNullOrEmpty(json) ? default : JsonSerializer.Deserialize<T>(json);
        }
        catch (JsonException)
        {
            return default;
        }
    }

    private async Task SaveAsync<T>(string key, T value)
    {
        await js.InvokeVoidAsync("localStorage.setItem", key, JsonSerializer.Serialize(value));
        Changed?.Invoke();
    }
}
