using HRSystem.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace HRSystem.Infrastructure.Identity;

public class ApplicationUser : IdentityUser<Guid>
{
    public Guid EmployeeId { get; set; }

    public Employee Employee { get; set; } = null!;

    public bool IsActive { get; set; } = true;

    public DateTimeOffset CreatedAt { get; set; }
        = DateTimeOffset.UtcNow;

    public DateTimeOffset? LastLoginAt { get; set; }

    public ICollection<UserDepartment> UserDepartments
    { get; set; } = new List<UserDepartment>();
}