using Microsoft.Extensions.Logging;
using StretchHelper.Classes;

namespace StretchHelper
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
            //All pages that need muscleGroups get this instance
            builder.Services.AddSingleton<Body>();
            //If the page requires body, register it
            builder.Services.AddTransient<MainPage>();
            builder.Services.AddTransient<StretchList>();
            builder.Services.AddTransient<StretchPerformance>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
