using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StockDamage.Domain.Entities;

namespace StockDamage._Infrastructure.Data.Configurations;

public class StockConfiguration : IEntityTypeConfiguration<Stock>
{
    public void Configure(EntityTypeBuilder<Stock> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).HasColumnName("AutoSlNo");
        builder.Property(e => e.SubItemCode).HasMaxLength(50).IsRequired();
        builder.Property(e => e.StockQuantity).HasPrecision(18, 4);

        builder.HasData(
            new Stock { Id = 1, SubItemCode = "ITEM001", StockQuantity = 500m },
            new Stock { Id = 2, SubItemCode = "ITEM002", StockQuantity = 200m },
            new Stock { Id = 3, SubItemCode = "ITEM003", StockQuantity = 150m }
        );
    }
}
