using UstaPlatform.Domain.Models;

namespace UstaPlatform.Domain.Models;

public class Usta
{
    public int Id { get; init; }
    public string Ad { get; set; } = string.Empty;
    public string Soyad { get; set; } = string.Empty;
    public string UzmanlikAlani { get; set; } = string.Empty;
    public string Telefon { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Adres { get; set; } = string.Empty;
    public decimal Puan { get; set; }
    public int Yogunluk { get; set; } // Günlük iş sayısı
    public DateTime KayitZamani { get; init; } = DateTime.Now;

    // Yoğunluğa göre otomatik aktiflik
    public bool Aktif
    {
        get
        {
            // 0 işteyse boşta → aktif kabul edilir
            // 3 veya üzerindeyse dolu → aktif değil
            return Yogunluk < 3;
        }
    }

    // Navigation properties
    public List<WorkOrder> IsEmirleri { get; set; } = new();
    public Schedule Takvim { get; set; } = new();
    public Route Rota { get; set; } = new();
    
    public string TamAd => $"{Ad} {Soyad}";
    public string UzmanlikBilgisi => $"{TamAd} - {UzmanlikAlani}";
}
