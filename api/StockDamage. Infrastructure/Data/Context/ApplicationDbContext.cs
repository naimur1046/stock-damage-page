using Microsoft.EntityFrameworkCore;
using StockDamage.Domain.Entities;

namespace StockDamage._Infrastructure.Context;

public class ApplicationDbContext : DbContext
{
    public DbSet<Godown> Godowns { get; set; }
    public DbSet<SubItemCode> SubItemCodes { get; set; }
    public DbSet<StockDamage> StockDamages { get; set; }
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }
}