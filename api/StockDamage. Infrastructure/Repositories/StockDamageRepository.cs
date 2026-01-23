using Microsoft.EntityFrameworkCore;
using StockDamage._Infrastructure.Context;
using StockDamage.Application.Interfaces;

namespace StockDamage._Infrastructure.Repositories;

public  class StockDamageRepository : IStockDamageRepository
{
    private readonly ApplicationDbContext _context;
    public StockDamageRepository( ApplicationDbContext context)
    {
        _context = context;
    }
    
    public async Task AddStockDamageAsync(IReadOnlyList<Domain.Entities.StockDamage> stockDamages)
    {
        await _context.StockDamages.AddRangeAsync(stockDamages);

    }
}