using UstaPlatform.Domain.Models;

namespace UstaPlatform.Domain.Interfaces;

public interface IRepository<T> where T : class
{
    Task<T?> GetByIdAsync(int id);
    Task<List<T>> GetAllAsync();
    Task<T> AddAsync(T entity);
    Task UpdateAsync(T entity);
    Task DeleteAsync(int id);
}

public interface IServiceRepository : IRepository<Service>
{
    Task<List<Service>> GetByCategoryIdAsync(int categoryId);
}

public interface ICategoryRepository : IRepository<Category>
{
}

public interface IPriceRuleRepository : IRepository<PriceRule>
{
    Task<List<PriceRule>> GetActiveRulesAsync();
}
