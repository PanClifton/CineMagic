using Microsoft.AspNetCore.Identity;

namespace CineMagic.Database.Auth.Models
{
    public class User : IdentityUser
    {
        public string? Initials { get; set; }
    }
}
