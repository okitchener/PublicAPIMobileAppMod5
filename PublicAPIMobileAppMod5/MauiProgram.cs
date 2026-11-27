using Microsoft.Extensions.Logging;
using PublicAPIMobileAppMod5.Services;
using System.Security.Authentication;

namespace PublicAPIMobileAppMod5
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            builder.Services.AddSingleton(_ =>
            {
                var handler = new HttpClientHandler
                {
                    SslProtocols = SslProtocols.Tls12 | SslProtocols.Tls13
                };

#if DEBUG
                // Development-only fallback for local trust-chain issues.
                handler.ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator;
#endif

                var client = new HttpClient(handler)
                {
                    BaseAddress = new Uri("https://api.mangadex.org/"),
                    Timeout = TimeSpan.FromSeconds(30)
                };

                client.DefaultRequestHeaders.UserAgent.ParseAdd("PublicAPIMobileAppMod5/1.0 (classroom project)");
                client.DefaultRequestHeaders.Accept.ParseAdd("application/json");

                return new MangaDexApiService(client);
            });

            builder.Services.AddSingleton<AppShell>();
            builder.Services.AddSingleton<MainPage>();
            builder.Services.AddTransient<MangaDetailPage>();

#if DEBUG
    		builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
