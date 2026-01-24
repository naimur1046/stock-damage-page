using StockDamage.Application.DTOs;

namespace StockDamage.Application.Interfaces;

public interface ISubItemCodeService
{
    Task<IReadOnlyList<SubItemCodeGetDto>> GetAllAsync();
    Task<SubItemCodeGetDto?> GetByIdAsync(int id);
}
