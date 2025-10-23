using UstaPlatform.Domain.Interfaces;
using UstaPlatform.Domain.Models;

namespace UstaPlatform.Infrastructure.Repositories;

public class InMemoryPriceRuleRepository : IPriceRuleRepository
{
    private readonly List<PriceRule> _priceRules = new();
    private int _nextId = 1;

    public InMemoryPriceRuleRepository()
    {
        SeedData();
    }

    public Task<PriceRule?> GetByIdAsync(int id)
    {
        return Task.FromResult(_priceRules.FirstOrDefault(r => r.Id == id));
    }

    public Task<List<PriceRule>> GetAllAsync()
    {
        return Task.FromResult(_priceRules.ToList());
    }

    public Task<PriceRule> AddAsync(PriceRule entity)
    {
        entity.Id = _nextId++;
        _priceRules.Add(entity);
        return Task.FromResult(entity);
    }

    public Task UpdateAsync(PriceRule entity)
    {
        var existing = _priceRules.FirstOrDefault(r => r.Id == entity.Id);
        if (existing != null)
        {
            var index = _priceRules.IndexOf(existing);
            _priceRules[index] = entity;
        }
        return Task.CompletedTask;
    }

    public Task DeleteAsync(int id)
    {
        var entity = _priceRules.FirstOrDefault(r => r.Id == id);
        if (entity != null)
        {
            _priceRules.Remove(entity);
        }
        return Task.CompletedTask;
    }

    public Task<List<PriceRule>> GetActiveRulesAsync()
    {
        return Task.FromResult(_priceRules.Where(r => r.IsActive).ToList());
    }

    private void SeedData()
    {
        var rules = new List<PriceRule>
        {
            new()
            {
                Id = 1,
                Name = "Acil Durum Surcharge",
                Description = "Acil durum hizmetleri için %50 ek ücret",
                AssemblyName = "EmergencySurchargePlugin",
                ClassName = "EmergencySurchargePlugin.EmergencySurchargeRule",
                IsActive = true,
                Priority = 100,
                Conditions = new List<PriceRuleCondition>
                {
                    new() { Id = 1, AttributeName = "Acil Durum", Operator = "equals", Value = "Evet", PriceRuleId = 1 }
                }
            },
            new()
            {
                Id = 2,
                Name = "Mesafe Bazlı Fiyatlandırma",
                Description = "Mesafeye göre fiyat hesaplama",
                AssemblyName = "DistanceBasedPricingPlugin",
                ClassName = "DistanceBasedPricingPlugin.DistanceBasedPricingRule",
                IsActive = true,
                Priority = 50,
                Conditions = new List<PriceRuleCondition>
                {
                    new() { Id = 2, AttributeName = "Mesafe", Operator = "greater_than", Value = "5", PriceRuleId = 2 }
                }
            },
            new()
            {
                Id = 3,
                Name = "Sadakat İndirimi",
                Description = "Sadık müşteriler için %10 indirim",
                AssemblyName = "LoyaltyDiscountPlugin",
                ClassName = "LoyaltyDiscountPlugin.LoyaltyDiscountRule",
                IsActive = true,
                Priority = 200, // En yüksek öncelik (indirimler genelde son uygulanır)
                Conditions = new List<PriceRuleCondition>
                {
                    new() { Id = 3, AttributeName = "Sadık Müşteri", Operator = "equals", Value = "Evet", PriceRuleId = 3 }
                }
            }
        };

        _priceRules.AddRange(rules);
    }
}
