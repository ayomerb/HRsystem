using Microsoft.AspNetCore.Identity;

namespace HRSystem.Infrastructure.Identity;

public class ApplicationRole : IdentityRole<Guid>
{
    public string? Description { get; set; }
}