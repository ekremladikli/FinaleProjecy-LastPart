using ButceTakip.Data;
using ButceTakip.Models;

namespace ButceTakip.Views;

public partial class GecmisPage : ContentPage
{
    ButceDatabase _db;
    public GecmisPage()
    {
        InitializeComponent();
        _db = IPlatformApplication.Current.Services.GetService<ButceDatabase>();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await ListeyiYukle();
    }

    async Task ListeyiYukle()
    {
        GecmisListe.ItemsSource = await _db.GetIslemlerAsync();
    }

    private async void OnSilClicked(object sender, EventArgs e)
    {
        var swipeItem = (SwipeItem)sender;
        var islem = (Islem)swipeItem.CommandParameter;
        
        bool cevap = await DisplayAlert("Sil", $"{islem.Baslik} silinsin mi?", "Evet", "Hayır");
        if (cevap)
        {
            await _db.DeleteIslemAsync(islem);
            await ListeyiYukle();
        }
    }
}