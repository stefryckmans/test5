using MauiIcons.FontAwesome.Solid;
using MauiIcons.FontAwesome.Brand;
using Microsoft.Extensions.Logging;
using MauiIcons.Core;
using BarkBuddy.ViewModels;
using BarkBuddy.Pages;
using BarkBuddy.Views.Register;
using BarkBuddy.Views.HomePage;
using BarkBuddy.Services;

namespace BarkBuddy
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseMauiIconsCore(x =>
                {
                    x.SetDefaultIconSize(30.0);
                    x.SetDefaultFontOverride(true);
                    x.SetDefaultIconAutoScaling(true);
                })
                .UseFontAwesomeSolidMauiIcons()
                .UseFontAwesomeBrandMauiIcons()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            builder.Services.AddSingleton<IMediaPicker>(MediaPicker.Default);
            builder.Services.AddSingleton<IAccountService, AccountService>();

            builder.Services.AddTransient<RegisterViewModel>();
            builder.Services.AddTransient<RegisterPage>();
            builder.Services.AddTransient<RegisterStep1View>();
            builder.Services.AddTransient<RegisterStep2View>();
            builder.Services.AddTransient<RegisterStep3View>();
            builder.Services.AddTransient<RegisterStep4View>();
            builder.Services.AddTransient<RegisterStep5View>();
            builder.Services.AddTransient<RegisterStep6View>();
            builder.Services.AddTransient<RegisterStep7View>();

            builder.Services.AddTransient<LoginViewModel>();
            builder.Services.AddTransient<LoginPage>();

            builder.Services.AddTransient<HomePageViewModel>();
            builder.Services.AddTransient<HomePage>();

            builder.Services.AddTransient<DiscoverViewModel>();
            builder.Services.AddTransient<DiscoverView>();
#if DEBUG
    		builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
