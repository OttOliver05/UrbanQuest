using Microsoft.Extensions.Logging;
using UrbanQuest.Services;
using UrbanQuest.ViewModels;
using UrbanQuest.Views;
using ZXing.Net.Maui.Controls;

namespace UrbanQuest;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .UseMauiMaps()       
            .UseBarcodeReader()  
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        
        builder.Services.AddSingleton<DatabaseService>();
        builder.Services.AddSingleton<PhotoService>();

        
        builder.Services.AddSingleton<MapViewModel>();
        builder.Services.AddSingleton<MapPage>();
        builder.Services.AddSingleton<ScannerViewModel>();
        builder.Services.AddSingleton<ScannerPage>();
        builder.Services.AddSingleton<CollectionViewModel>();
        builder.Services.AddSingleton<CollectionPage>();

        
        builder.Services.AddTransient<StampDetailViewModel>();
        builder.Services.AddTransient<StampDetailPage>();

        
        builder.Services.AddTransient<QrScanPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif
        return builder.Build();
    }
}