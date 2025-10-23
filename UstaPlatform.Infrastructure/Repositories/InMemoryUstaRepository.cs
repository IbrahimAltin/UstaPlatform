using UstaPlatform.Domain.Interfaces;
using UstaPlatform.Domain.Models;

namespace UstaPlatform.Infrastructure.Repositories;

public class InMemoryUstaRepository : IUstaRepository
{
    private readonly List<Usta> _ustalar;

    public InMemoryUstaRepository()
    {
        _ustalar = new List<Usta>
        {
            new()
            {
                Id = 1,
                Ad = "Ayşe",
                Soyad = "Yılmaz",
                UzmanlikAlani = "Temizlik",
                Telefon = "0555 123 4567",
                Email = "ayse@example.com",
                Adres = "Arcadia / Merkez",
                Puan = 4.7m,
                Yogunluk = 0
            },
            new()
            {
                Id = 2,
                Ad = "Mehmet",
                Soyad = "Kaya",
                UzmanlikAlani = "Elektrik",
                Telefon = "0555 987 6543",
                Email = "mehmet@example.com",
                Adres = "Arcadia / Kuzey",
                Puan = 4.9m,
                Yogunluk = 0
            },
            new()
            {
                Id = 3,
                Ad = "Selim",
                Soyad = "Demir",
                UzmanlikAlani = "Nakliye",
                Telefon = "0555 555 1212",
                Email = "selim@example.com",
                Adres = "Arcadia / Güney",
                Puan = 4.6m,
                Yogunluk = 0
            },
            new()
            {
                Id = 4,
                Ad = "Barış",
                Soyad = "Yılmaz",
                UzmanlikAlani = "Temizlik",
                Telefon = "0555 123 4568",
                Email = "baris@example.com",
                Adres = "Arcadia / Merkez",
                Puan = 4.2m,
                Yogunluk = 0
            }
        };
    }

    public Task<Usta?> GetByServiceAsync(Service service)
    {
        // Hizmet adı veya kategorisine göre uzmanlık eşleşmesi
        var uygunUstalar = _ustalar
            .Where(u =>
                service.Name.Contains(u.UzmanlikAlani, StringComparison.OrdinalIgnoreCase) ||
                service.Category?.Name.Contains(u.UzmanlikAlani, StringComparison.OrdinalIgnoreCase) == true)
            .Where(u => u.Aktif)
            .OrderBy(u => u.Yogunluk) // en az yoğun olanı al
            .ThenByDescending(u => u.Puan)
            .ToList();

        return Task.FromResult(uygunUstalar.FirstOrDefault());
    }

    public Task<List<Usta>> GetAllAsync()
    {
        return Task.FromResult(_ustalar.ToList());
    }

    public Task IncreaseWorkloadAsync(int ustaId)
    {
        var usta = _ustalar.FirstOrDefault(u => u.Id == ustaId);
        if (usta != null)
            usta.Yogunluk++;
        return Task.CompletedTask;
    }

}
