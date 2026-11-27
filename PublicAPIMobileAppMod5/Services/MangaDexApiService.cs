using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using PublicAPIMobileAppMod5.Models;

namespace PublicAPIMobileAppMod5.Services;

public class MangaDexApiService(HttpClient httpClient)
{
    private const string DefaultDescription = "No description available.";

    public async Task<IReadOnlyList<MangaSummary>> SearchMangaAsync(string? searchText, int limit = 20, CancellationToken cancellationToken = default)
    {
        var trimmedSearch = searchText?.Trim();
        var requestUri = $"manga?limit={limit}&includes[]=cover_art&contentRating[]=safe&contentRating[]=suggestive";

        if (!string.IsNullOrWhiteSpace(trimmedSearch))
        {
            var encodedSearch = Uri.EscapeDataString(trimmedSearch);
            requestUri += $"&title={encodedSearch}";
        }

        var response = await httpClient.GetFromJsonAsync<MangaDexCollectionResponse>(requestUri, cancellationToken);
        if (response?.Data is null)
        {
            return [];
        }

        return response.Data.Select(MapSummary).ToList();
    }

    public async Task<MangaDetail?> GetMangaByIdAsync(string mangaId, CancellationToken cancellationToken = default)
    {
        var response = await httpClient.GetFromJsonAsync<MangaDexSingleResponse>($"manga/{mangaId}?includes[]=cover_art", cancellationToken);
        if (response?.Data is null)
        {
            return null;
        }

        var item = response.Data;
        var summary = MapSummary(item);

        return new MangaDetail
        {
            Id = summary.Id,
            Title = summary.Title,
            CoverImageUrl = summary.CoverImageUrl,
            Year = summary.Year,
            Status = summary.Status,
            ContentRating = summary.ContentRating,
            Description = PickLocalizedText(item.Attributes?.Description, DefaultDescription)
        };
    }

    private static MangaSummary MapSummary(MangaData item)
    {
        var title = PickLocalizedText(item.Attributes?.Title, "Untitled");
        var coverFileName = item.Relationships?
            .FirstOrDefault(r => string.Equals(r.Type, "cover_art", StringComparison.OrdinalIgnoreCase))
            ?.Attributes.GetFileName();

        return new MangaSummary
        {
            Id = item.Id ?? string.Empty,
            Title = title,
            Year = item.Attributes?.Year,
            Status = item.Attributes?.Status,
            ContentRating = item.Attributes?.ContentRating,
            CoverImageUrl = BuildCoverUrl(item.Id, coverFileName)
        };
    }

    private static string PickLocalizedText(Dictionary<string, string>? localizedValues, string fallback)
    {
        if (localizedValues is null || localizedValues.Count == 0)
        {
            return fallback;
        }

        if (localizedValues.TryGetValue("en", out var english) && !string.IsNullOrWhiteSpace(english))
        {
            return english;
        }

        var first = localizedValues.Values.FirstOrDefault(v => !string.IsNullOrWhiteSpace(v));
        return string.IsNullOrWhiteSpace(first) ? fallback : first;
    }

    private static string? BuildCoverUrl(string? mangaId, string? fileName)
    {
        if (string.IsNullOrWhiteSpace(mangaId) || string.IsNullOrWhiteSpace(fileName))
        {
            return null;
        }

        return $"https://uploads.mangadex.org/covers/{mangaId}/{fileName}.256.jpg";
    }

    private sealed class MangaDexCollectionResponse
    {
        [JsonPropertyName("data")]
        public List<MangaData>? Data { get; set; }
    }

    private sealed class MangaDexSingleResponse
    {
        [JsonPropertyName("data")]
        public MangaData? Data { get; set; }
    }

    private sealed class MangaData
    {
        [JsonPropertyName("id")]
        public string? Id { get; set; }

        [JsonPropertyName("attributes")]
        public MangaAttributes? Attributes { get; set; }

        [JsonPropertyName("relationships")]
        public List<MangaRelationship>? Relationships { get; set; }
    }

    private sealed class MangaAttributes
    {
        [JsonPropertyName("title")]
        public Dictionary<string, string>? Title { get; set; }

        [JsonPropertyName("description")]
        public Dictionary<string, string>? Description { get; set; }

        [JsonPropertyName("year")]
        public int? Year { get; set; }

        [JsonPropertyName("status")]
        public string? Status { get; set; }

        [JsonPropertyName("contentRating")]
        public string? ContentRating { get; set; }
    }

    private sealed class MangaRelationship
    {
        [JsonPropertyName("type")]
        public string? Type { get; set; }

        [JsonPropertyName("attributes")]
        public JsonElement Attributes { get; set; }
    }
}

internal static class JsonElementExtensions
{
    public static string? GetFileName(this JsonElement value)
    {
        if (value.ValueKind != JsonValueKind.Object)
        {
            return null;
        }

        if (value.TryGetProperty("fileName", out var fileNameProperty))
        {
            return fileNameProperty.GetString();
        }

        return null;
    }
}