using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using HrManagement.Domain.Entities;

namespace HrManagement.Infrastructure.Persistence.Configurations
{
    public class DepartmentEntityConfiguration : IEntityTypeConfiguration<Department>
    {
        public void Configure(EntityTypeBuilder<Department> builder)
        {
            builder.ToTable("departments");

            builder.HasKey(d => d.Id);
            builder.Property(d => d.Id).HasColumnName("id");

            builder.Property(d => d.Name)
                .IsRequired()
                .HasMaxLength(100)
                .HasColumnName("name");

            builder.Property(d => d.Description)
                .HasMaxLength(500)
                .HasColumnName("description");

            builder.Property(d => d.CreatedAt).HasColumnName("created_at");
            builder.Property(d => d.UpdatedAt).HasColumnName("updated_at");
        }
    }
}