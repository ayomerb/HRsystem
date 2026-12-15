using HRSystem.Domain.Common;
using HRSystem.Domain.Entities;
using HRSystem.Domain.Enums;

namespace HRSystem.Infrastructure.Identity;

public class RegistrationCode : BaseEntity
{
    public string CodeHash { get; set; } = string.Empty;

    public Guid EmployeeId { get; set; }

    public Guid? DepartmentId { get; set; }

    public UserRole Role { get; set; }

    public Guid? CreatedByUserId { get; set; }

    public DateTimeOffset ExpiresAt { get; set; }

    public DateTimeOffset? UsedAt { get; set; }

    public bool IsRevoked { get; set; }

    public Employee Employee { get; set; } = null!;

    public Department? Department { get; set; }

    public ApplicationUser? CreatedByUser { get; set; }
}