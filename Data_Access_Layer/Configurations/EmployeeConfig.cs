using Data_Access_Layer.Enums;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Data_Access_Layer.Configurations;

internal class EmployeeConfig : IEntityTypeConfiguration<Employee>
{
    public void Configure(EntityTypeBuilder<Employee> builder)
    {
        builder.Property(e => e.Name)
            .HasColumnType("VarChar")
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(e => e.Image)
            .HasColumnType("VarChar")
            .HasMaxLength(256)
            .IsRequired(false);

        builder.Property(e => e.Email)
           .HasColumnType("VarChar")
           .HasMaxLength(30)
           .IsRequired(false);

        builder.Property(e => e.PhoneNumber)
            .HasColumnType("Char")
            .HasMaxLength(11)
            .IsRequired(false);

        builder.Property(e => e.Salary)
            .HasColumnType("decimal(10,2)")
            .IsRequired();

        builder.Property(e => e.Gender)
            .HasConversion(x => x.ToString(),
            y => Enum.Parse<Gender>(y));
         
        builder.Property(e => e.EmployeeType)
            .HasConversion(x => x.ToString(),
            y => Enum.Parse<EmployeeType>(y));

        builder.HasOne(e => e.Department)
            .WithMany(d => d.Employees)
            .HasForeignKey(e => e.DepartmentId);
    }
}
