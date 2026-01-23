using StockDamage.Application.DTOs;
using StockDamage.Application.Interfaces;

namespace StockDamage.Application.Services;

public class GodownService : IGodownService
{
    private readonly IGodownRepository _repository;

    public GodownService(IGodownRepository repository)
    {
        _repository = repository;
    }
    
    public async Task<IReadOnlyList<GodownGetDto>> GetGodownsAsync()
    {
        var godowns = await _repository.GetAllAsync();

        return godowns.Select(g => new GodownGetDto
        {
            AutoSlNo = g.AutoSlNo,
            GodownNo = g.GodownNo,
            GodownName = g.GodownName
        }).ToList();
    }
}