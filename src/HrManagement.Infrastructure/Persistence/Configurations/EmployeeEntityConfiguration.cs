using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using HrManagement.Domain.Entities;

namespace HrManagement.Infrastructure.Persistence.Configurations;

public class EmployeeEntityConfiguration : IEntityTypeConfiguration<Employee>
{
    public void Configure(EntityTypeBuilder<Employee> builder)
    {
        builder.ToTable("employees");

        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).HasColumnName("id");

        builder.Property(e => e.Name)
            .IsRequired()
            .HasMaxLength(100)
            .HasColumnName("name");

        builder.Property(e => e.Position)
            .IsRequired()
            .HasMaxLength(50)
            .HasColumnName("position");

        builder.Property(e => e.Salary)
            .IsRequired()
            .HasColumnType("decimal(18,2)")
            .HasColumnName("salary");

        builder.Property(e => e.HireDate)
            .IsRequired()
            .HasColumnName("hire_date");

        builder.Property(e => e.DepartmentId)
            .IsRequired()
            .HasColumnName("department_id");

        builder.Property(e => e.CreatedAt).HasColumnName("created_at");
        builder.Property(e => e.UpdatedAt).HasColumnName("updated_at");

        builder.HasOne(e => e.Department)
            .WithMany(d => d.Employees)
            .HasForeignKey(e => e.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}