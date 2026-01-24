using StockDamage.Application.DTOs;
using StockDamage.Application.Interfaces;

namespace StockDamage.Application.Services;

public class SubItemCodeService : ISubItemCodeService
{
    private readonly ISubItemCodeRepository _repository;

    public SubItemCodeService(ISubItemCodeRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<SubItemCodeGetDto>> GetAllAsync()
    {
        var items = await _repository.GetAllAsync();
        return items.Select(i => new SubItemCodeGetDto
        {
            Id = i.Id,
            SubItemCode = i.SubItemCodeValue,
            SubItemName = i.SubItemName,
            Unit = i.Unit,
            Weight = i.Weight
        }).ToList();
    }

    public async Task<SubItemCodeGetDto?> GetByIdAsync(int id)
    {
        var item = await _repository.GetByIdAsync(id);
        if (item == null) return null;

        return new SubItemCodeGetDto
        {
            Id = item.Id,
            SubItemCode = item.SubItemCodeValue,
            SubItemName = item.SubItemName,
            Unit = item.Unit,
            Weight = item.Weight
        };
    }
}
