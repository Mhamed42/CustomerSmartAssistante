using Microsoft.AspNetCore.Identity;

namespace CustomerSmartAssistante.Models.User
{
    public class ApplicationUser : IdentityUser
    {
        public string? NationalId { get; set; }
    }
}
