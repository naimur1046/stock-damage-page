using Microsoft.EntityFrameworkCore;
using StockDamage._Infrastructure.Context;
using StockDamage.Application.Interfaces;
using StockDamage.Domain.Entities;

namespace StockDamage._Infrastructure.Repositories;

public class StockDamageRepository : IStockDamageRepository
{
    private readonly ApplicationDbContext _context;

    public StockDamageRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<StockDamageEntry>> GetAllAsync()
    {
        return await _context.StockDamageEntries
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<StockDamageEntry?> GetByIdAsync(int id)
    {
        return await _context.StockDamageEntries
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task AddAsync(StockDamageEntry entity)
    {
        await _context.StockDamageEntries.AddAsync(entity);
    }

    public void Update(StockDamageEntry entity)
    {
        _context.StockDamageEntries.Update(entity);
    }

    public void Delete(StockDamageEntry entity)
    {
        _context.StockDamageEntries.Remove(entity);
    }
}
