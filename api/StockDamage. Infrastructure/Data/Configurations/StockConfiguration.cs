using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StockDamage.Domain.Entities;

namespace StockDamage._Infrastructure.Data.Configurations;

public class StockConfiguration : IEntityTypeConfiguration<Stock>
{
    public void Configure(EntityTypeBuilder<Stock> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.SubItemCode).HasMaxLength(50).IsRequired();
        builder.Property(e => e.StockQuantity).HasPrecision(18, 4);
    }
}
