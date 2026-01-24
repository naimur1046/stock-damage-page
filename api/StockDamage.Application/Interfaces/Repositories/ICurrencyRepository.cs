using StockDamage.Domain.Entities;

namespace StockDamage.Application.Interfaces;

public interface ICurrencyRepository
{
    Task<IReadOnlyList<Currency>> GetAllAsync();
    Task<Currency?> GetByIdAsync(int id);
}
