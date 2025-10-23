using UstaPlatform.Domain.Models;

namespace UstaPlatform.Domain.Models;

public class WorkOrder
{
    public int Id { get; init; }
    public string Baslik { get; set; } = string.Empty;
    public string Aciklama { get; set; } = string.Empty;
    public decimal Fiyat { get; set; }
    public DateTime BaslangicTarihi { get; set; }
    public DateTime? BitisTarihi { get; set; }
    public string Durum { get; set; } = "Planlandı"; // Planlandı, Başladı, Tamamlandı, İptal
    public string Adres { get; set; } = string.Empty;
    public string EkNotlar { get; set; } = string.Empty;
    public DateTime OlusturmaTarihi { get; init; } = DateTime.Now;
    
    // Foreign Keys
    public int TalepId { get; set; }
    public int UstaId { get; set; }
    
    // Navigation properties
    public Talep Talep { get; set; } = null!;
    public Usta Usta { get; set; } = null!;
    
    public string IsEmriBilgisi => $"{Baslik} - {Usta.TamAd}";
    public bool TamamlandiMi => Durum == "Tamamlandı";
    public TimeSpan? Sure => BitisTarihi.HasValue ? BitisTarihi.Value - BaslangicTarihi : null;
}
