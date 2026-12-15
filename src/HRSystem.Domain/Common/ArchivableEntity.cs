namespace HRSystem.Domain.Common;

public abstract class ArchivableEntity : BaseEntity
{
    public bool IsArchived { get; set; }

    public DateTimeOffset? ArchivedAt { get; set; }
}