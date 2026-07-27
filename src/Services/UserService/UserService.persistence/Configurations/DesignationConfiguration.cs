using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UserService.Domain.Entities;

namespace UserService.persistence;

public class DesignationConfiguration : IEntityTypeConfiguration<Designation>
{
    public void Configure(EntityTypeBuilder<Designation> builder)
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
