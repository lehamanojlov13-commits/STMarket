
using System.Net.Http.Json;
using System.Text.Json.Serialization;

namespace STMarket.Server.Services;

public class ItemCatalogService
{
    private readonly HttpClient _httpClient;

    private const string ListingUrl =
        "https://raw.githubusercontent.com/EXBO-Studio/stalzone-database/main/ru/listing.json";

    public ItemCatalogService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<CatalogItem>> GetAllItemsAsync()
    {
        var entries = await _httpClient
            .GetFromJsonAsync<List<ListingEntry>>(ListingUrl);

        if (entries == null)
            return new List<CatalogItem>();

        return entries
            .Where(x => !string.IsNullOrWhiteSpace(x.Data))
            .Select(x => new CatalogItem
            {
                Id = Path.GetFileNameWithoutExtension(x.Data),
                Name = x.Name?.Lines?.Ru ?? "Неизвестный предмет",
                Category = GetCategory(x.Data)
            })
            .OrderBy(x => x.Name)
            .ToList();
    }

    private static string GetCategory(string data)
    {
        var parts = data.Split(
            '/',
            StringSplitOptions.RemoveEmptyEntries);

        if (parts.Length < 3)
            return "other";

        return string.Join(
            '/',
            parts.Skip(1).Take(parts.Length - 2));
    }

    private class ListingEntry
    {
        [JsonPropertyName("data")]
        public string Data { get; set; } = "";

        [JsonPropertyName("name")]
        public Translation? Name { get; set; }
    }

    private class Translation
    {
        [JsonPropertyName("lines")]
        public TranslationLines? Lines { get; set; }
    }

    private class TranslationLines
    {
        [JsonPropertyName("ru")]
        public string? Ru { get; set; }
    }
}

public class CatalogItem
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
}
