using Microsoft.EntityFrameworkCore;
using StockDamage._Infrastructure.Context;
using StockDamage.Application.Interfaces;
using StockDamage.Domain.Entities;

namespace StockDamage._Infrastructure.Repositories;

public class SubItemCodeRepository : ISubItemCodeRepository
{
    private readonly ApplicationDbContext _context;

    public SubItemCodeRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<SubItemCode>> GetAllAsync()
    {
        return await _context.SubItemCodes
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<SubItemCode?> GetByIdAsync(int id)
    {
        return await _context.SubItemCodes
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id);
    }
}
