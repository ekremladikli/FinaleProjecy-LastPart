using ButceTakip.Data;

namespace ButceTakip.Views;

public partial class OzetPage : ContentPage
{
    ButceDatabase _db;
    public OzetPage()
    {
        InitializeComponent();
        _db = IPlatformApplication.Current.Services.GetService<ButceDatabase>();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        var islemler = await _db.GetIslemlerAsync();
        
        
        SonIslemlerListe.ItemsSource = islemler.Take(5);
        
        double gelir = islemler.Where(x => x.GelirMi).Sum(x => x.Tutar);
        double gider = islemler.Where(x => !x.GelirMi).Sum(x => x.Tutar);
        double bakiye = gelir - gider;

        BakiyeLabel.Text = $"{bakiye:F2} ₺";
    }
}