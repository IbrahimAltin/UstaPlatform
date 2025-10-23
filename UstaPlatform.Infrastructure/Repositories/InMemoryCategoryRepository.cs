using UstaPlatform.Domain.Interfaces;
using UstaPlatform.Domain.Models;

namespace UstaPlatform.Infrastructure.Repositories;

public class InMemoryCategoryRepository : ICategoryRepository
{
    private readonly List<Category> _categories = new();
    private int _nextId = 1;

    public InMemoryCategoryRepository()
    {
        SeedData();
    }

    public Task<Category?> GetByIdAsync(int id)
    {
        return Task.FromResult(_categories.FirstOrDefault(c => c.Id == id));
    }

    public Task<List<Category>> GetAllAsync()
    {
        return Task.FromResult(_categories.ToList());
    }

    public Task<Category> AddAsync(Category entity)
    {
        entity.Id = _nextId++;
        _categories.Add(entity);
        return Task.FromResult(entity);
    }

    public Task UpdateAsync(Category entity)
    {
        var existing = _categories.FirstOrDefault(c => c.Id == entity.Id);
        if (existing != null)
        {
            var index = _categories.IndexOf(existing);
            _categories[index] = entity;
        }
        return Task.CompletedTask;
    }

    public Task DeleteAsync(int id)
    {
        var entity = _categories.FirstOrDefault(c => c.Id == id);
        if (entity != null)
        {
            _categories.Remove(entity);
        }
        return Task.CompletedTask;
    }

    private void SeedData()
    {
        var categories = new List<Category>
        {
            new() { Id = 1, Name = "Temizlik", Description = "Ev ve ofis temizlik hizmetleri" },
            new() { Id = 2, Name = "Tamir", Description = "Elektrik, su tesisatı ve genel tamir hizmetleri" },
            new() { Id = 3, Name = "Nakliye", Description = "Eşya taşıma ve nakliye hizmetleri" }
        };

        _categories.AddRange(categories);
    }
}
