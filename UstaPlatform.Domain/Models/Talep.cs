using UstaPlatform.Domain.Models;

namespace UstaPlatform.Domain.Models;

public class Talep
{
    public int Id { get; init; }
    public string Baslik { get; set; } = string.Empty;
    public string Aciklama { get; set; } = string.Empty;
    public string Kategori { get; set; } = string.Empty;
    public string Adres { get; set; } = string.Empty;
    public DateTime TalepTarihi { get; init; } = DateTime.Now;
    public DateTime? TercihEdilenTarih { get; set; }
    public string Aciliyet { get; set; } = "Normal"; // Normal, Acil, Kritik
    public string Durum { get; set; } = "Beklemede"; // Beklemede, Atanmış, Tamamlandı, İptal
    public decimal TahminiFiyat { get; set; }
    public string EkNotlar { get; set; } = string.Empty;
    
    // Foreign Keys
    public int VatandasId { get; set; }
    public int? UstaId { get; set; }
    
    // Navigation properties
    public Vatandas Vatandas { get; set; } = null!;
    public Usta? Usta { get; set; }
    public WorkOrder? IsEmri { get; set; }
    
    public string TalepBilgisi => $"{Baslik} - {Kategori}";
    public bool AcilMi => Aciliyet == "Acil" || Aciliyet == "Kritik";
    public bool AtanmisMi => UstaId.HasValue;
}
