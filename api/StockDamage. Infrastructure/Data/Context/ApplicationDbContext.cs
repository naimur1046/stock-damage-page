using Microsoft.EntityFrameworkCore;
using StockDamage.Domain.Entities;

namespace StockDamage._Infrastructure.Context;

public class ApplicationDbContext : DbContext
{
    public DbSet<Godown> Godowns { get; set; }
    public DbSet<SubItemCode> SubItemCodes { get; set; }
    public DbSet<Stock> Stocks { get; set; }
    public DbSet<Currency> Currencies { get; set; }
    public DbSet<Employee> Employees { get; set; }
    public DbSet<StockDamageEntry> StockDamageEntries { get; set; }

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }
}
