using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StockDamage.Domain.Entities;

namespace StockDamage._Infrastructure.Data.Configurations;

public class SubItemCodeConfiguration : IEntityTypeConfiguration<SubItemCode>
{
    public void Configure(EntityTypeBuilder<SubItemCode> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).HasColumnName("AutoSlNo");
        builder.Property(e => e.SubItemCodeValue).HasMaxLength(50).IsRequired();
        builder.Property(e => e.SubItemName).HasMaxLength(200).IsRequired();
        builder.Property(e => e.Unit).HasMaxLength(50).IsRequired();
        builder.Property(e => e.Weight).HasPrecision(18, 4);

        builder.HasData(
            new SubItemCode { Id = 1, SubItemCodeValue = "ITEM001", SubItemName = "Steel Rod 10mm", Unit = "KG", Weight = 1.5m },
            new SubItemCode { Id = 2, SubItemCodeValue = "ITEM002", SubItemName = "Cement Bag 50kg", Unit = "BAG", Weight = 50m },
            new SubItemCode { Id = 3, SubItemCodeValue = "ITEM003", SubItemName = "Paint Can 5L", Unit = "CAN", Weight = 5.5m }
        );
    }
}
