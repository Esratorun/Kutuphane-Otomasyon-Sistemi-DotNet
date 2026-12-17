using Microsoft.Extensions.Logging;
using KutuphaneOtomasyon.MAUI.Views;
using KutuphaneOtomasyon.MAUI.Services;
using System;
using System.Net.Http;
using KutuphaneOtomasyon.MAUI.ViewModels;
using CommunityToolkit.Maui;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Maui.Devices;

namespace KutuphaneOtomasyon.MAUI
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

#if DEBUG
            builder.Logging.AddDebug();
#endif
            builder.Services.AddSingleton(sp =>
            {
                HttpClientHandler handler = new HttpClientHandler();
#if DEBUG
                handler.ServerCertificateCustomValidationCallback = (message, cert, chain, errors) =>
                {
                    if (cert != null && cert.Issuer.Equals("CN=localhost", StringComparison.OrdinalIgnoreCase))
                        return true;
                    return errors == System.Net.Security.SslPolicyErrors.None;
                };
#endif
                var baseAddress = DeviceInfo.Platform == DevicePlatform.Android ? "http://10.0.2.2:5067" : "https://localhost:7105";
                return new HttpClient(new TokenHandler(handler)) { BaseAddress = new Uri(baseAddress) };
            });

            builder.Services.AddSingleton<KutuphaneApiClient>();

            // ViewModels
            builder.Services.AddTransient<GirisPageViewModel>();
            builder.Services.AddTransient<AdminPanelPageViewModel>();
            builder.Services.AddTransient<KitaplarPageViewModel>();
            builder.Services.AddTransient<OduncListesiPageViewModel>();
            builder.Services.AddTransient<OduncVermePageViewModel>();
            builder.Services.AddTransient<PersonelDuzenleEkleModalViewModel>();
            builder.Services.AddTransient<PersonellerPageViewModel>();
            builder.Services.AddTransient<PersonelPanelPageViewModel>();
            builder.Services.AddTransient<UyeDuzenleEkleModalViewModel>();
            builder.Services.AddTransient<UyelerPageViewModel>();
            builder.Services.AddTransient<UyePanelPageViewModel>();
            builder.Services.AddTransient<OduncKitaplarimViewModel>();
            builder.Services.AddTransient<KitapGecmisimViewModel>();
            builder.Services.AddTransient<UyeKitapAramaViewModel>();
            builder.Services.AddTransient<KitapViewModel>();
            builder.Services.AddTransient<BildirimlerViewModel>();


            // Views
            builder.Services.AddTransient<AcilisSayfasi>();
            builder.Services.AddTransient<AdminPanelPage>();
            builder.Services.AddTransient<GirisPage>();
            builder.Services.AddTransient<KayitPage>();
            builder.Services.AddTransient<KitapDetaylariModal>();
            builder.Services.AddTransient<KitapDuzenleEkleModal>();
            builder.Services.AddTransient<KitaplarPage>();
            builder.Services.AddTransient<OduncListesiPage>();
            builder.Services.AddTransient<OduncVermePage>();
            builder.Services.AddTransient<PersonelDuzenleEkleModal>();
            builder.Services.AddTransient<PersonellerPage>();
            builder.Services.AddTransient<PersonelPanelPage>();
            builder.Services.AddTransient<UyeDuzenleEkleModal>();
            builder.Services.AddTransient<UyelerPage>();
            builder.Services.AddTransient<UyePanelPage>();
            builder.Services.AddTransient<OduncKitaplarimPage>();
            builder.Services.AddTransient<KitapGecmisimPage>();
            builder.Services.AddTransient<UyeKitapAramaPage>();
            builder.Services.AddTransient<BildirimlerPage>();

            return builder.Build();
        }
    }
}