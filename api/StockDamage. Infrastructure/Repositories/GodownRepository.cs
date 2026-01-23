using Microsoft.EntityFrameworkCore;
using StockDamage._Infrastructure.Context;
using StockDamage.Application.Interfaces;
using StockDamage.Domain.Entities;

namespace StockDamage._Infrastructure.Repositories;

public class GodownRepository : IGodownRepository
{
    private readonly ApplicationDbContext _context;
    public GodownRepository( ApplicationDbContext context)
    {
        _context = context;
    }
    
    public async Task<IReadOnlyList<Godown>> GetAllAsync()
    {
        return await _context.Godowns.
            AsNoTracking().
            ToListAsync();
    }
}