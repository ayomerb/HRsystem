using HRSystem.Domain.Common;

namespace HRSystem.Domain.Entities;

public class EmployeePosition : BaseEntity
{
    public Guid EmployeeId { get; set; }

    public Guid PositionId { get; set; }

    public bool IsPrimary { get; set; }

    public DateOnly StartDate { get; set; }

    public DateOnly? EndDate { get; set; }

    public Employee Employee { get; set; } = null!;

    public Position Position { get; set; } = null!;
}