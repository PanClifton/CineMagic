using Microsoft.AspNetCore.Identity;

namespace CineMagic.Database.Identity.Models
{
    public class User : IdentityUser
    {
        public string? Initials { get; set; }
    }
}
