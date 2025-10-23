using UstaPlatform.Domain.Models;

namespace UstaPlatform.Domain.Interfaces;

public interface IUstaRepository
{
    Task<Usta?> GetByServiceAsync(Service service);
    Task<List<Usta>> GetAllAsync();
    Task IncreaseWorkloadAsync(int ustaId);

}
