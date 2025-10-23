using UstaPlatform.Domain.Models;

namespace UstaPlatform.Domain.Models;

public class Vatandas
{
    public int Id { get; init; }
    public string Ad { get; set; } = string.Empty;
    public string Soyad { get; set; } = string.Empty;
    public string Telefon { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Adres { get; set; } = string.Empty;
    public DateTime KayitZamani { get; init; } = DateTime.Now;
    public bool Aktif { get; set; } = true;
    
    // Navigation properties
    public List<Talep> Talepler { get; set; } = new();
    
    public string TamAd => $"{Ad} {Soyad}";
    public string IletisimBilgisi => $"{TamAd} - {Telefon}";
}
