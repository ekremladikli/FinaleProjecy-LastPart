using SQLite;

namespace ButceTakip.Models;

public class Islem
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string Baslik { get; set; } // Örn: Market, Maaş
    public double Tutar { get; set; }  // Örn: 150.0
    public bool GelirMi { get; set; }  // True ise Gelir, False ise Gider
    public DateTime Tarih { get; set; }
}