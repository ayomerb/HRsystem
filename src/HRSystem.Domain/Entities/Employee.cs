using HRSystem.Domain.Common;

namespace HRSystem.Domain.Entities;

public class Employee : ArchivableEntity
{
    public string PersonnelNumber { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public string FirstName { get; set; } = string.Empty;

    public string MiddleName { get; set; } = string.Empty;

    public DateOnly BirthDate { get; set; }

    public string PhoneNumber { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public DateOnly HireDate { get; set; }

    public DateOnly? DismissalDate { get; set; }

    public string FullName =>
        $"{LastName} {FirstName} {MiddleName}".Trim();

    public ICollection<EmployeePosition> EmployeePositions
    { get; set; } = new List<EmployeePosition>();
}