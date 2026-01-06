using ButceTakip.Data;

namespace ButceTakip.Views;

public partial class RaporPage : ContentPage
{
    ButceDatabase _db;
    public RaporPage()
    {
        InitializeComponent();
        _db = IPlatformApplication.Current.Services.GetService<ButceDatabase>();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await Hesapla();
    }

    private async void OnYenileClicked(object sender, EventArgs e)
    {
        await Hesapla();
    }

    async Task Hesapla()
    {
        var liste = await _db.GetIslemlerAsync();
        
        double gelir = liste.Where(x => x.GelirMi).Sum(x => x.Tutar);
        double gider = liste.Where(x => !x.GelirMi).Sum(x => x.Tutar);
        double net = gelir - gider;

        GelirLabel.Text = $"{gelir:F2} ₺";
        GiderLabel.Text = $"{gider:F2} ₺";
        NetLabel.Text = $"{net:F2} ₺";
    }
}