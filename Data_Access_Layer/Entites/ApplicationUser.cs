using Microsoft.AspNetCore.Identity;

namespace Data_Access_Layer.Entites;

public class ApplicationUser : IdentityUser
{
    public string FirstName { get; set; } = default!;
    public string LastName { get; set; } = default!;
}
