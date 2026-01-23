using KutuphaneOtomasyon.MAUI.Views;

namespace KutuphaneOtomasyon.MAUI;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute(nameof(KitaplarPage), typeof(KitaplarPage));
        Routing.RegisterRoute(nameof(UyelerPage), typeof(UyelerPage));
        Routing.RegisterRoute(nameof(PersonellerPage), typeof(PersonellerPage));
        Routing.RegisterRoute(nameof(OduncListesiPage), typeof(OduncListesiPage));
        Routing.RegisterRoute(nameof(OduncVermePage), typeof(OduncVermePage));
        Routing.RegisterRoute(nameof(OduncKitaplarimPage), typeof(OduncKitaplarimPage));
        Routing.RegisterRoute(nameof(KitapGecmisimPage), typeof(KitapGecmisimPage));
        Routing.RegisterRoute(nameof(KitapDetaylariModal), typeof(KitapDetaylariModal));
        Routing.RegisterRoute(nameof(KitapDuzenleEkleModal), typeof(KitapDuzenleEkleModal));
        Routing.RegisterRoute(nameof(UyeDuzenleEkleModal), typeof(UyeDuzenleEkleModal));
        Routing.RegisterRoute(nameof(PersonelDuzenleEkleModal), typeof(PersonelDuzenleEkleModal));
        Routing.RegisterRoute(nameof(UyeKitapAramaPage), typeof(UyeKitapAramaPage));
        Routing.RegisterRoute(nameof(BildirimlerPage), typeof(BildirimlerPage));
    }
}