namespace PublicAPIMobileAppMod5.Models;

public class MangaSummary
{
    public string Id { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? CoverImageUrl { get; set; }
    public int? Year { get; set; }
    public string? Status { get; set; }
    public string? ContentRating { get; set; }
}