using HRSystem.Domain.Common;

namespace HRSystem.Domain.Entities;

public class Position : ArchivableEntity
{
    public Guid DepartmentId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public Department Department { get; set; } = null!;

    public ICollection<EmployeePosition> EmployeePositions
    { get; set; } = new List<EmployeePosition>();
}