using HRSystem.Domain.Common;

namespace HRSystem.Domain.Entities;

public class Department : ArchivableEntity
{
    public Guid EnterpriseId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public Enterprise Enterprise { get; set; } = null!;

    public ICollection<Position> Positions { get; set; }
        = new List<Position>();
}