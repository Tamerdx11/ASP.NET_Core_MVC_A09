using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace Data_Access_Layer.Context;

public class CompanyDbContext(DbContextOptions<CompanyDbContext> options) 
    : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Department> Departments { get; set; }
    public DbSet<Employee> Employees { get; set; }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<ApplicationUser>(builder => 
        {
            builder.Property(u => u.FirstName)
            .HasColumnType("NVarChar")
            .HasMaxLength(256);
            builder.Property(u => u.LastName)
            .HasColumnType("NVarChar")
            .HasMaxLength(256);
        });

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(CompanyDbContext).Assembly);
    }
}
