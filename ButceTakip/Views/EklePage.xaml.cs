using ButceTakip.Data;
using ButceTakip.Models;

namespace ButceTakip.Views;

public partial class EklePage : ContentPage
{
    ButceDatabase _db;
    bool _gelirMi = false; 

    public EklePage()
    {
        InitializeComponent();
        _db = IPlatformApplication.Current.Services.GetService<ButceDatabase>();
        BtnGider.Opacity = 1; 
        TarihSecici.Date = DateTime.Today;
    }

    private void TurSecildi(object sender, EventArgs e)
    {
        var btn = (Button)sender;
        if (btn == BtnGelir)
        {
            _gelirMi = true;
            BtnGelir.Opacity = 1;
            BtnGider.Opacity = 0.5;
        }
        else
        {
            _gelirMi = false;
            BtnGelir.Opacity = 0.5;
            BtnGider.Opacity = 1;
        }
    }

    private async void OnKaydetClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(BaslikEntry.Text) || string.IsNullOrWhiteSpace(TutarEntry.Text))
        {
            await DisplayAlert("Hata", "Lütfen tüm alanları doldurun", "Tamam");
            return;
        }

        if (double.TryParse(TutarEntry.Text, out double tutar))
        {
            var islem = new Islem
            {
                Baslik = BaslikEntry.Text,
                Tutar = tutar,
                GelirMi = _gelirMi,
                Tarih = TarihSecici.Date
            };

            await _db.SaveIslemAsync(islem);
            await DisplayAlert("Başarılı", "İşlem kaydedildi", "Tamam");
            
            BaslikEntry.Text = "";
            TutarEntry.Text = "";
        }
    }
}