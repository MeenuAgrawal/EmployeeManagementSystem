using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UserService.Domain.Entities;

namespace UserService.persistence;

public class DepartmentConfiguration : IEntityTypeConfiguration<Department>
{
    public void Configure(EntityTypeBuilder<Department> builder)
    {
         builder.HasKey(_=>_.Id);
        builder.Property(_=>_.Code).HasMaxLength(10).IsRequired();
        builder.Property(_=>_.Name).HasMaxLength(100).IsRequired();
        builder.Property(_=>_.Description).HasMaxLength(250);
        builder.Property(x => x.RowVersion)
       .IsRowVersion()
       .ValueGeneratedOnAddOrUpdate();
        builder.HasIndex(_=>_.Code).IsUnique();
    }
}
