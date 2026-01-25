using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StockDamage.Domain.Entities;

namespace StockDamage._Infrastructure.Data.Configurations;

public class CurrencyConfiguration : IEntityTypeConfiguration<Currency>
{
    public void Configure(EntityTypeBuilder<Currency> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).HasColumnName("AutoSlNo");
        builder.Property(e => e.CurrencyName).HasMaxLength(50).IsRequired();
        builder.Property(e => e.ConversionRate).HasPrecision(18, 6);

        builder.HasData(
            new Currency { Id = 1, CurrencyName = "BDT", ConversionRate = 1.0m },
            new Currency { Id = 2, CurrencyName = "USD", ConversionRate = 110.50m },
            new Currency { Id = 3, CurrencyName = "EUR", ConversionRate = 120.75m }
        );
    }
}
