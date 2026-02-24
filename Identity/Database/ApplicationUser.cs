using Microsoft.AspNetCore.Identity;

namespace Identity.Database
{
    public class ApplicationUser : IdentityUser
    {
        public bool IsActive { get; set; }
    }
}
