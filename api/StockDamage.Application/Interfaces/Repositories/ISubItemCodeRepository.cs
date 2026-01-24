using StockDamage.Domain.Entities;

namespace StockDamage.Application.Interfaces;

public interface ISubItemCodeRepository
{
    Task<IReadOnlyList<SubItemCode>> GetAllAsync();
    Task<SubItemCode?> GetByIdAsync(int id);
}
