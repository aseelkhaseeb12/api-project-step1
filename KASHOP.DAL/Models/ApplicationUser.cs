using Microsoft.AspNetCore.Identity;

namespace KASHOP.DAL.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; }
        public string? City { get; set; }
        public string? Street { get; set; }
        public DateTimeOffset? BlockUntil { get; set; }
        public string? BlockReason { get; set; }
    }
}
