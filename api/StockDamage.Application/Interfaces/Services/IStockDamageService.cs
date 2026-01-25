using StockDamage.Application.DTOs;

namespace StockDamage.Application.Interfaces;

public interface IStockDamageService
{
    Task<IReadOnlyList<StockDamageEntryGetDto>> GetStockDamageEntriesAsync();
    Task<StockDamageEntryGetDto?> GetStockDamageEntryByIdAsync(int id);
}
