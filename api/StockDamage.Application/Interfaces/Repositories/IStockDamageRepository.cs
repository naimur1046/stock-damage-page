using StockDamage.Domain.Entities;

namespace StockDamage.Application.Interfaces;

public interface IStockDamageRepository
{
    Task<IReadOnlyList<StockDamageEntry>> GetAllAsync();
    Task<StockDamageEntry?> GetByIdAsync(int id);
    Task AddAsync(StockDamageEntry entity);
    void Update(StockDamageEntry entity);
    void Delete(StockDamageEntry entity);
}
