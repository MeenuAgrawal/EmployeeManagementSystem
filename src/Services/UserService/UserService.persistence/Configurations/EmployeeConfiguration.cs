using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UserService.Domain.Entities;

namespace UserService.persistence;

public class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
{
    public void Configure(EntityTypeBuilder<Employee> builder)
    {
        builder.HasKey(_ => _.Id);
        builder.Property(_ => _.EmployeeCode).HasMaxLength(10).IsRequired();
        builder.Property(_ => _.FirstName).HasMaxLength(50).IsRequired();
        builder.Property(_ => _.LastName).HasMaxLength(50).IsRequired();
        builder.Property(_ => _.JoiningDate).IsRequired();
        builder.HasOne(_ => _.Department).WithMany(_ => _.Employees).HasForeignKey(_ => _.DepartmentId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(_ => _.Designation).WithMany(_ => _.Employees).HasForeignKey(_ => _.DesignationId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(_ => _.RowVersion).IsRowVersion().ValueGeneratedOnAddOrUpdate();
        builder.HasOne(_=>_.ApplicationUser).WithOne(_=>_.Employee).HasForeignKey<Employee>(_=>_.UserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(_ => _.UserId).IsUnique();
    }
}
