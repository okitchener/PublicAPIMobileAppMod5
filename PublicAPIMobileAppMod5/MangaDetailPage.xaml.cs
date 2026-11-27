using PublicAPIMobileAppMod5.Services;

namespace PublicAPIMobileAppMod5;

[QueryProperty(nameof(MangaId), "mangaId")]
public partial class MangaDetailPage : ContentPage
{
    private readonly MangaDexApiService _mangaDexApiService;
    private string? _mangaId;
    private bool _isLoaded;

    public string? MangaId
    {
        get => _mangaId;
        set
        {
            _mangaId = value;
            _isLoaded = false;
        }
    }

    public MangaDetailPage(MangaDexApiService mangaDexApiService)
    {
        InitializeComponent();
        _mangaDexApiService = mangaDexApiService;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (_isLoaded || string.IsNullOrWhiteSpace(MangaId))
        {
            return;
        }

        _isLoaded = true;
        await LoadDetailsAsync(MangaId);
    }

    private async Task LoadDetailsAsync(string mangaId)
    {
        SetLoading(true);
        SetStatus(null);

        try
        {
            var detail = await _mangaDexApiService.GetMangaByIdAsync(mangaId);
            if (detail is null)
            {
                SetStatus("Manga details were not found.");
                return;
            }

            TitleLabel.Text = detail.Title;
            MetaLabel.Text = $"Status: {detail.Status ?? "Unknown"}  •  Year: {detail.Year?.ToString() ?? "Unknown"}";
            DescriptionLabel.Text = detail.Description;
            CoverImage.Source = detail.CoverImageUrl;
        }
        catch (Exception)
        {
            SetStatus("Unable to load details. Check your network and try again.");
        }
        finally
        {
            SetLoading(false);
        }
    }

    private void SetStatus(string? message)
    {
        StatusLabel.Text = message;
        StatusLabel.IsVisible = !string.IsNullOrWhiteSpace(message);
    }

    private void SetLoading(bool isLoading)
    {
        LoadingIndicator.IsVisible = isLoading;
        LoadingIndicator.IsRunning = isLoading;
    }
}