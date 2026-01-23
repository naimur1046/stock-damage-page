using StockDamage.Domain.Entities;
namespace StockDamage.Application.Interfaces;

public interface IStockDamageRepository
{
    Task AddRangeAsync(IReadOnlyList<StockDamage> stockDamages);
}
