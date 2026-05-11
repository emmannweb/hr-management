using Microsoft.EntityFrameworkCore;
using HrManagement.Domain.Entities;
using HrManagement.Infrastructure.Persistence.Configurations;

namespace HrManagement.Infrastructure.Persistence;

public class ApplicationDbContext : DbContext
{

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }
    public DbSet<Employee> Employees { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfiguration(new EmployeeEntityConfiguration());
    }
}