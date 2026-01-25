using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StockDamage.Domain.Entities;

namespace StockDamage._Infrastructure.Data.Configurations;

public class GodownConfiguration : IEntityTypeConfiguration<Godown>
{
    public void Configure(EntityTypeBuilder<Godown> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.GodownNo).HasMaxLength(50).IsRequired();
        builder.Property(e => e.GodownName).HasMaxLength(200).IsRequired();
    }
}
