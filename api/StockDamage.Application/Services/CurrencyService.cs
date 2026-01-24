using StockDamage.Application.DTOs;
using StockDamage.Application.Interfaces;

namespace StockDamage.Application.Services;

public class CurrencyService : ICurrencyService
{
    private readonly ICurrencyRepository _repository;

    public CurrencyService(ICurrencyRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<CurrencyGetDto>> GetAllAsync()
    {
        var currencies = await _repository.GetAllAsync();
        return currencies.Select(c => new CurrencyGetDto
        {
            Id = c.Id,
            CurrencyName = c.CurrencyName,
            ConversionRate = c.ConversionRate
        }).ToList();
    }

    public async Task<CurrencyGetDto?> GetByIdAsync(int id)
    {
        var currency = await _repository.GetByIdAsync(id);
        if (currency == null) return null;

        return new CurrencyGetDto
        {
            Id = currency.Id,
            CurrencyName = currency.CurrencyName,
            ConversionRate = currency.ConversionRate
        };
    }
}
