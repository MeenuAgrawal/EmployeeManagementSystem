using Microsoft.AspNetCore.Identity;
using UserService.Domain.Entities;

namespace UserService.Domain.Entities;

public class ApplicationUser : IdentityUser<Guid>
{
    public Employee? Employee { get; set; }
}
