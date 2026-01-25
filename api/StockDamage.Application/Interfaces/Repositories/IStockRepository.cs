using StockDamage.Domain.Entities;

namespace StockDamage.Application.Interfaces;

public interface IStockRepository
{
    Task<IReadOnlyList<Stock>> GetAllAsync();
    Task<Stock?> GetBySubItemCodeAsync(string subItemCode);
}
