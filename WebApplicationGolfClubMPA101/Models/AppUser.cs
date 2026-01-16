using Microsoft.AspNetCore.Identity;

namespace WebApplicationGolfClubMPA101.Models
{
    public class AppUser : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;
    }
}
