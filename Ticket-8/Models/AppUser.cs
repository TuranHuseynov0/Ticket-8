using Microsoft.AspNetCore.Identity;

namespace Ticket_8.Models
{
    public class AppUser : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;
    }
}
