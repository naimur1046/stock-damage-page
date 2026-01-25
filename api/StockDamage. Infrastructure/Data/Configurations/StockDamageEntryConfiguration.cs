using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StockDamage.Domain.Entities;

namespace StockDamage._Infrastructure.Data.Configurations;

public class StockDamageEntryConfiguration : IEntityTypeConfiguration<StockDamageEntry>
{
    public void Configure(EntityTypeBuilder<StockDamageEntry> builder)
    {
        builder.HasKey(e => e.Id);

        builder.Property(e => e.VoucherNo).HasMaxLength(50).IsRequired();
        builder.Property(e => e.Date).IsRequired();
        builder.Property(e => e.GodownAutoSlNo).IsRequired();
        builder.Property(e => e.WarehouseName).HasMaxLength(200).IsRequired();
        builder.Property(e => e.SubItemAutoSlNo).IsRequired();
        builder.Property(e => e.ItemCode).HasMaxLength(50).IsRequired();
        builder.Property(e => e.ItemName).HasMaxLength(200).IsRequired();
        builder.Property(e => e.BatchNo).HasMaxLength(50).IsRequired();
        builder.Property(e => e.Stock).HasPrecision(18, 4);
        builder.Property(e => e.Unit).HasMaxLength(50).IsRequired();
        builder.Property(e => e.Quantity).HasPrecision(18, 4);
        builder.Property(e => e.Rate).HasPrecision(18, 4);
        builder.Property(e => e.TotalAmount).HasPrecision(18, 4);
        builder.Property(e => e.CurrencyAutoSlNo).IsRequired();
        builder.Property(e => e.CurrencyName).HasMaxLength(50).IsRequired();
        builder.Property(e => e.ExchangeRateInBDT).HasPrecision(18, 6);
        builder.Property(e => e.AmountIn).HasPrecision(18, 4);
        builder.Property(e => e.EmployeeAutoSlNo).IsRequired();
        builder.Property(e => e.EmployeeName).HasMaxLength(200).IsRequired();
        builder.Property(e => e.DrACHead).HasMaxLength(100).IsRequired();
        builder.Property(e => e.Comments).HasMaxLength(500).IsRequired();
        builder.Property(e => e.CreatedDate).IsRequired();
    }
}
