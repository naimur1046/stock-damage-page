using StockDamage.Application.DTOs;

namespace StockDamage.Application.Interfaces;

public interface IStockService
{
    Task<IReadOnlyList<StockGetDto>> GetAllAsync();
    Task<StockGetDto?> GetBySubItemCodeAsync(string subItemCode);
}
