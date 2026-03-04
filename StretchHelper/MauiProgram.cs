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
            //NOTE: Possible candidate for singleton is the "bubble" or the body model.
            //If the page requires body (or any other dependency), register it
            builder.Services.AddTransient<MainPage>();
            builder.Services.AddTransient<StretchList>();
            builder.Services.AddTransient<StretchPerformance>();
            builder.Services.AddTransient<FeedbackMain>();
            builder.Services.AddTransient<FeedbackDetailed>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
