using Microsoft.AspNetCore.Identity;

namespace DeliverySystem.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? FullName { get; set; }
        public string? RoleType { get; set; }
    }
}