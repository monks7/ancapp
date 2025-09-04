using Microsoft.Extensions.Logging;
using AncestralApp.ViewModels;
using AncestralApp.Views;
using AncestralApp.Services;
using Supabase;

namespace AncestralApp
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

            builder.Services.AddSingleton<AboutViewModel>();
            builder.Services.AddSingleton<AboutPage>();

            //Supabase
            var url = "https://vvbctzjvonemsjnsdvvv.supabase.co";
            var anonKey = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpc3MiOiJzdXBhYmFzZSIsInJlZiI6InZ2YmN0emp2b25lbXNqbnNkdnZ2Iiwicm9sZSI6ImFub24iLCJpYXQiOjE3NTY0ODMzMjAsImV4cCI6MjA3MjA1OTMyMH0.TNTRVXxaLhLVkKOvRcLHIvHdID8_k-zTQnUAi0LmJjg";

            var supabase = new Client(url, anonKey, new SupabaseOptions
            {
                AutoRefreshToken = true,
                AutoConnectRealtime = false
            });

            //DI
            builder.Services.AddSingleton(supabase);
            builder.Services.AddSingleton<ClienteService>();
            builder.Services.AddTransient<ClientesViewModel>();
            //builder.Services.AddTransient<ClientesPage>();
            builder.Services.AddTransient<AncestralApp.ViewModels.ClienteDetailViewModel>();
            builder.Services.AddSingleton<TipoPrecioService>();


#if DEBUG
            builder.Logging.AddDebug();
#endif
            var app = builder.Build();
            ServiceHelper.Initialize(app.Services);
            return app;
        }
    }
}
