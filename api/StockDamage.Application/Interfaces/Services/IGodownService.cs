using StockDamage.Application.DTOs;

namespace StockDamage.Application.Interfaces;

public interface IGodownService
{
    Task<IReadOnlyList<GodownGetDto>> GetGodownsAsync();
}