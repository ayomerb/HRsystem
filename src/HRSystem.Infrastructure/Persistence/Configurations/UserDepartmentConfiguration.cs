using HRSystem.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HRSystem.Infrastructure.Persistence.Configurations;

public class UserDepartmentConfiguration
    : IEntityTypeConfiguration<UserDepartment>
{
    public void Configure(
        EntityTypeBuilder<UserDepartment> builder)
    {
        builder.ToTable("UserDepartments");

        builder.HasKey(x => x.Id);

        builder.HasIndex(x => new
        {
            x.UserId,
            x.DepartmentId
        })
        .IsUnique();

        builder.HasIndex(x => x.UserId)
            .IsUnique()
            .HasFilter("\"IsPrimary\" = TRUE");

        builder.HasOne(x => x.User)
            .WithMany(x => x.UserDepartments)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Department)
            .WithMany()
            .HasForeignKey(x => x.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}