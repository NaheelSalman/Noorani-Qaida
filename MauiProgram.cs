using Microsoft.Extensions.Logging;
using NooraniQaida.Services;
using NooraniQaida.ViewModels;

namespace NooraniQaida;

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
        // 🚨 ADD THIS: Register the service and the ViewModels
        builder.Services.AddSingleton<ReadingHistoryService>(); // Service is a singleton
        builder.Services.AddSingleton<MainViewModel>();
        builder.Services.AddTransient<ReaderViewModel>(); // Reader is transient

        // Also ensure your Pages are registered to receive the ViewModels
        builder.Services.AddSingleton<NooraniQaida.Views.MainPage>();
        builder.Services.AddTransient<NooraniQaida.Views.ReaderPage>();
#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
