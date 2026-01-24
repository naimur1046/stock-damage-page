using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StockDamage.Domain.Entities;

namespace StockDamage._Infrastructure.Data.Configurations;

public class SubItemCodeConfiguration : IEntityTypeConfiguration<SubItemCode>
{
    public void Configure(EntityTypeBuilder<SubItemCode> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.SubItemCodeValue).HasMaxLength(50).IsRequired();
        builder.Property(e => e.SubItemName).HasMaxLength(200).IsRequired();
        builder.Property(e => e.Unit).HasMaxLength(50);
        builder.Property(e => e.Weight).HasPrecision(18, 4);
    }
}
