using UstaPlatform.Domain.Models;

namespace UstaPlatform.Domain.Models;

public class Route : IEnumerable<(int X, int Y)>
{
    private readonly List<(int X, int Y)> _adresler = new();
    
    public int Id { get; init; }
    public string Ad { get; set; } = string.Empty;
    public DateTime Tarih { get; set; } = DateTime.Today;
    public int UstaId { get; set; }
    
    // Navigation property
    public Usta Usta { get; set; } = null!;
    
    // IEnumerable implementation
    public IEnumerator<(int X, int Y)> GetEnumerator() => _adresler.GetEnumerator();
    System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator();
    
    // Collection initializer support
    public void Add(int X, int Y)
    {
        _adresler.Add((X, Y));
    }
    
    public void Add((int X, int Y) adres)
    {
        _adresler.Add(adres);
    }
    
    public int AdresSayisi => _adresler.Count;
    public bool BosMu => _adresler.Count == 0;
    
    public void Temizle()
    {
        _adresler.Clear();
    }
    
    public List<(int X, int Y)> AdresleriGetir() => _adresler.ToList();
    
    public string RotaBilgisi => $"{Ad} - {Tarih:dd.MM.yyyy} ({AdresSayisi} adres)";
}
