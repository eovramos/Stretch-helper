using Microsoft.Extensions.Logging;
using CommunityToolkit.Maui;
using StretchHelper.Classes;
using StretchHelper.Data;

namespace StretchHelper
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });
            //Database is needed prior to the body for DI to body
            builder.Services.AddSingleton<PointsDatabase>();
            //All pages that need muscleGroups get this instance
            builder.Services.AddSingleton<Body>();
            //If the page requires body (or any other dependency), register it
            builder.Services.AddSingleton<MainPage>();
            builder.Services.AddSingleton<StretchList>();
            builder.Services.AddTransient<StretchPerformance>();
            builder.Services.AddSingleton<FeedbackMain>();
            builder.Services.AddSingleton<FeedbackDetailed>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
