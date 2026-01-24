using StockDamage.Domain.Entities;

namespace StockDamage.Application.Interfaces;

public interface IStockDamageRepository
{
    Task<IReadOnlyList<StockDamageEntry>> GetAllAsync();
    Task<string> GenerateVoucherNoAsync();
    Task SaveEntriesAsync(IEnumerable<StockDamageEntry> entries);
}
