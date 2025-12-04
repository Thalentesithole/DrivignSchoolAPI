using Microsoft.AspNetCore.Identity;

namespace DrivingSchool.API.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? FullName { get; set; }
    }
}
