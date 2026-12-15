using HRSystem.Domain.Common;
using HRSystem.Domain.Entities;

namespace HRSystem.Infrastructure.Identity;

public class UserDepartment : BaseEntity
{
    public Guid UserId { get; set; }

    public Guid DepartmentId { get; set; }

    public bool IsPrimary { get; set; }

    public ApplicationUser User { get; set; } = null!;

    public Department Department { get; set; } = null!;
}