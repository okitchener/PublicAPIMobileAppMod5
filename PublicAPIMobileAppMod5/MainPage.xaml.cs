using System.Collections.ObjectModel;
using PublicAPIMobileAppMod5.Models;
using PublicAPIMobileAppMod5.Services;

namespace PublicAPIMobileAppMod5;

public partial class MainPage : ContentPage
{
    private readonly MangaDexApiService _mangaDexApiService;
    private readonly ObservableCollection<MangaSummary> _items = [];
    private bool _isInitialized;

    public MainPage(MangaDexApiService mangaDexApiService)
    {
        InitializeComponent();
        _mangaDexApiService = mangaDexApiService;
        MangaCollectionView.ItemsSource = _items;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (_isInitialized)
        {
            return;
        }

        _isInitialized = true;
        await LoadMangaAsync();
    }

    private async void OnSearchClicked(object? sender, EventArgs e)
    {
        await LoadMangaAsync(SearchBar.Text);
    }

    private async void OnRefreshClicked(object? sender, EventArgs e)
    {
        await LoadMangaAsync(SearchBar.Text);
    }

    private async void OnSearchButtonPressed(object? sender, EventArgs e)
    {
        await LoadMangaAsync(SearchBar.Text);
    }

    private async Task LoadMangaAsync(string? searchText = null)
    {
        SetLoading(true);
        SetStatus(null);

        try
        {
            var results = await _mangaDexApiService.SearchMangaAsync(searchText);

            _items.Clear();
            foreach (var manga in results)
            {
                _items.Add(manga);
            }

            if (_items.Count == 0)
            {
                SetStatus("No manga found for this search.");
            }
        }
        catch (Exception)
        {
            SetStatus("Unable to load data. Check your network and try again.");
        }
        finally
        {
            SetLoading(false);
        }
    }

    private async void OnMangaSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not MangaSummary selected)
        {
            return;
        }

        MangaCollectionView.SelectedItem = null;
        await Shell.Current.GoToAsync($"{nameof(MangaDetailPage)}?mangaId={selected.Id}");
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
        MangaCollectionView.IsEnabled = !isLoading;
    }
}
