using Microsoft.AspNetCore.Identity;

namespace EduKate.Models
{
    public class AppUser:IdentityUser
    {
        public string Fullname { get; set; }
    }
}
