using UstaPlatform.Domain.Models;

namespace UstaPlatform.Domain.Models;

public class Schedule
{
    private readonly Dictionary<DateOnly, List<WorkOrder>> _takvim = new();
    
    public int Id { get; init; }
    public int UstaId { get; set; }
    public string Ad { get; set; } = string.Empty;
    
    // Navigation property
    public Usta Usta { get; set; } = null!;
    
    // Indexer - Schedule[DateOnly gun]
    public List<WorkOrder> this[DateOnly gun]
    {
        get
        {
            if (_takvim.TryGetValue(gun, out var isEmirleri))
                return isEmirleri;
            return new List<WorkOrder>();
        }
    }
    
    public void IsEmriEkle(WorkOrder isEmri)
    {
        var tarih = DateOnly.FromDateTime(isEmri.BaslangicTarihi);
        
        if (!_takvim.ContainsKey(tarih))
            _takvim[tarih] = new List<WorkOrder>();
            
        _takvim[tarih].Add(isEmri);
    }
    
    public void IsEmriCikar(WorkOrder isEmri)
    {
        var tarih = DateOnly.FromDateTime(isEmri.BaslangicTarihi);
        
        if (_takvim.ContainsKey(tarih))
        {
            _takvim[tarih].Remove(isEmri);
            
            if (_takvim[tarih].Count == 0)
                _takvim.Remove(tarih);
        }
    }
    
    public bool TarihDoluMu(DateOnly tarih)
    {
        return _takvim.ContainsKey(tarih) && _takvim[tarih].Count > 0;
    }
    
    public int TarihIsEmriSayisi(DateOnly tarih)
    {
        return _takvim.ContainsKey(tarih) ? _takvim[tarih].Count : 0;
    }
    
    public List<DateOnly> DoluTarihler()
    {
        return _takvim.Keys.OrderBy(t => t).ToList();
    }
    
    public List<WorkOrder> TumIsEmirleri()
    {
        return _takvim.Values.SelectMany(x => x).ToList();
    }
    
    public string TakvimBilgisi => $"{Ad} - {Usta.TamAd} ({DoluTarihler().Count} gün)";
}
