using Microsoft.AspNetCore.Identity;

namespace ElconRiesgosApi.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string NombreCompleto { get; set; }
    }
}
