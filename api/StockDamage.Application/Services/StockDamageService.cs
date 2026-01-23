using StockDamage.Application.Interfaces;

namespace StockDamage.Application.Services;

public class StockDamageService
{
    private readonly IStockDamageRepository _repository;

    public StockDamageService(IStockDamageRepository repository)
    {
        _repository = repository;
    }
}