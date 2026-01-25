using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StockDamage.Domain.Entities;

namespace StockDamage._Infrastructure.Data.Configurations;

public class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
{
    public void Configure(EntityTypeBuilder<Employee> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).HasColumnName("AutoSlNo");
        builder.Property(e => e.EmployeeCode).HasMaxLength(50).IsRequired();
        builder.Property(e => e.EmployeeName).HasMaxLength(200).IsRequired();

        builder.HasData(
            new Employee { Id = 1, EmployeeCode = "EMP001", EmployeeName = "John Doe" },
            new Employee { Id = 2, EmployeeCode = "EMP002", EmployeeName = "Jane Smith" },
            new Employee { Id = 3, EmployeeCode = "EMP003", EmployeeName = "Robert Johnson" }
        );
    }
}
