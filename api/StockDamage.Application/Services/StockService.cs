using StockDamage.Application.DTOs;
using StockDamage.Application.Interfaces;

namespace StockDamage.Application.Services;

public class StockService : IStockService
{
    private readonly IStockRepository _repository;

    public StockService(IStockRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<StockGetDto>> GetAllAsync()
    {
        var stocks = await _repository.GetAllAsync();
        return stocks.Select(s => new StockGetDto
        {
            Id = s.Id,
            SubItemCode = s.SubItemCode,
            StockQuantity = s.StockQuantity
        }).ToList();
    }

    public async Task<StockGetDto?> GetBySubItemCodeAsync(string subItemCode)
    {
        var stock = await _repository.GetBySubItemCodeAsync(subItemCode);
        if (stock == null) return null;

        return new StockGetDto
        {
            Id = stock.Id,
            SubItemCode = stock.SubItemCode,
            StockQuantity = stock.StockQuantity
        };
    }
}
