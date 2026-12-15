using HRSystem.Domain.Common;

namespace HRSystem.Domain.Entities;

public class Enterprise : BaseEntity
{
    public string Name { get; set; } = string.Empty;

    public string? ShortName { get; set; }

    public string? Address { get; set; }

    public string? PhoneNumber { get; set; }

    public string? Email { get; set; }

    public string? LogoPath { get; set; }

    public ICollection<Department> Departments { get; set; }
        = new List<Department>();
}