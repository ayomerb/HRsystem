using HRSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HRSystem.Infrastructure.Persistence.Configurations;

public class EmployeePositionConfiguration
    : IEntityTypeConfiguration<EmployeePosition>
{
    public void Configure(
        EntityTypeBuilder<EmployeePosition> builder)
    {
        builder.ToTable("EmployeePositions");

        builder.HasKey(x => x.Id);

        builder.HasOne(x => x.Employee)
            .WithMany(x => x.EmployeePositions)
            .HasForeignKey(x => x.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Position)
            .WithMany(x => x.EmployeePositions)
            .HasForeignKey(x => x.PositionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.EmployeeId)
            .IsUnique()
            .HasFilter("\"IsPrimary\" = TRUE AND \"EndDate\" IS NULL");
    }
}