using Microsoft.EntityFrameworkCore;
using StockDamage._Infrastructure.Context;
using StockDamage.Application.Interfaces;
using StockDamage.Domain.Entities;

namespace StockDamage._Infrastructure.Repositories;

public class StockRepository : IStockRepository
{
    private readonly ApplicationDbContext _context;

    public StockRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Stock>> GetAllAsync()
    {
        return await _context.Stocks
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Stock?> GetBySubItemCodeAsync(string subItemCode)
    {
        return await _context.Stocks
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.SubItemCode == subItemCode);
    }
}
