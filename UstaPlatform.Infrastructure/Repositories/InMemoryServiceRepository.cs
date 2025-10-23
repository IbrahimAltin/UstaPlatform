using UstaPlatform.Domain.Interfaces;
using UstaPlatform.Domain.Models;

namespace UstaPlatform.Infrastructure.Repositories;

public class InMemoryServiceRepository : IServiceRepository
{
    private readonly List<Service> _services = new();
    private int _nextId = 1;

    public InMemoryServiceRepository()
    {
        // Örnek veriler
        SeedData();
    }

    public Task<Service?> GetByIdAsync(int id)
    {
        return Task.FromResult(_services.FirstOrDefault(s => s.Id == id));
    }

    public Task<List<Service>> GetAllAsync()
    {
        return Task.FromResult(_services.ToList());
    }

    public Task<Service> AddAsync(Service entity)
    {
        entity.Id = _nextId++;
        _services.Add(entity);
        return Task.FromResult(entity);
    }

    public Task UpdateAsync(Service entity)
    {
        var existing = _services.FirstOrDefault(s => s.Id == entity.Id);
        if (existing != null)
        {
            var index = _services.IndexOf(existing);
            _services[index] = entity;
        }
        return Task.CompletedTask;
    }

    public Task DeleteAsync(int id)
    {
        var entity = _services.FirstOrDefault(s => s.Id == id);
        if (entity != null)
        {
            _services.Remove(entity);
        }
        return Task.CompletedTask;
    }

    public Task<List<Service>> GetByCategoryIdAsync(int categoryId)
    {
        return Task.FromResult(_services.Where(s => s.CategoryId == categoryId).ToList());
    }

    private void SeedData()
    {
        var categories = new List<Category>
        {
            new() { Id = 1, Name = "Temizlik", Description = "Ev ve ofis temizlik hizmetleri" },
            new() { Id = 2, Name = "Tamir", Description = "Elektrik, su tesisatı ve genel tamir hizmetleri" },
            new() { Id = 3, Name = "Nakliye", Description = "Eşya taşıma ve nakliye hizmetleri" }
        };

        var services = new List<Service>
        {
            new() 
            { 
                Id = 1, 
                Name = "Ev Temizliği", 
                Description = "Genel ev temizlik hizmeti", 
                BasePrice = 150, 
                CategoryId = 1,
                Category = categories[0],
                Attributes = new List<ServiceAttribute>
                {
                    new() { Id = 1, Name = "Ev Büyüklüğü", Value = "3+1", ServiceId = 1 },
                    new() { Id = 2, Name = "Temizlik Türü", Value = "Genel", ServiceId = 1 },
                    new() { Id = 7, Name = "Sadık Müşteri", Value = "Evet", ServiceId = 1 }
                }
            },
            new() 
            { 
                Id = 2, 
                Name = "Elektrik Arızası", 
                Description = "Elektrik tesisatı arıza giderme", 
                BasePrice = 200, 
                CategoryId = 2,
                Category = categories[1],
                Attributes = new List<ServiceAttribute>
                {
                    new() { Id = 3, Name = "Arıza Türü", Value = "Elektrik", ServiceId = 2 },
                    new() { Id = 4, Name = "Acil Durum", Value = "Evet", ServiceId = 2 }
                }
            },
            new() 
            { 
                Id = 3, 
                Name = "Eşya Taşıma", 
                Description = "Ev eşyası taşıma hizmeti", 
                BasePrice = 300, 
                CategoryId = 3,
                Category = categories[2],
                Attributes = new List<ServiceAttribute>
                {
                    new() { Id = 5, Name = "Mesafe", Value = "10", ServiceId = 3 },
                    new() { Id = 6, Name = "Eşya Miktarı", Value = "Orta", ServiceId = 3 }
                }
            }
        };

        _services.AddRange(services);
    }
}
