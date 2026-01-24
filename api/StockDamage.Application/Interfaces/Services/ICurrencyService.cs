using StockDamage.Application.DTOs;

namespace StockDamage.Application.Interfaces;

public interface ICurrencyService
{
    Task<IReadOnlyList<CurrencyGetDto>> GetAllAsync();
    Task<CurrencyGetDto?> GetByIdAsync(int id);
}
