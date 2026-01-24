using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StockDamage.Domain.Entities;

namespace StockDamage._Infrastructure.Data.Configurations;

public class CurrencyConfiguration : IEntityTypeConfiguration<Currency>
{
    public void Configure(EntityTypeBuilder<Currency> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.CurrencyName).HasMaxLength(50).IsRequired();
        builder.Property(e => e.ConversionRate).HasPrecision(18, 6);
    }
}
