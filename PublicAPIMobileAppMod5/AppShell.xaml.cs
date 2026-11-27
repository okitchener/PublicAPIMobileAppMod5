namespace PublicAPIMobileAppMod5;

public partial class AppShell : Shell
{
    public AppShell(MainPage mainPage)
    {
        InitializeComponent();

        Items.Add(new ShellContent
        {
            Title = "Manga",
            Route = nameof(MainPage),
            Content = mainPage
        });

        Routing.RegisterRoute(nameof(MangaDetailPage), typeof(MangaDetailPage));
    }
}
