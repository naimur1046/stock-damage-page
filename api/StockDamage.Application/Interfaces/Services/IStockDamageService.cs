using StockDamage.Application.DTOs;

namespace StockDamage.Application.Interfaces;

public interface IStockDamageService
{
    Task SaveStockDamageAsync(List<StockDamageCreateDto> items);
}