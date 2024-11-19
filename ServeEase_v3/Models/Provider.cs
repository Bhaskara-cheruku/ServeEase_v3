using System.ComponentModel.DataAnnotations;

namespace ServeEase_v3.Models
{
    public class Provider
    {
        public int Id { get; set; }

        // Foreign key to the User (Identity) table
        public string UserId { get; set; }
        public User User { get; set; }

        [Required]
        public string BusinessName { get; set; }
        public bool IsApproved { get; set; } = false; // Default to not approved

        // List of services this provider offers
        public ICollection<Service> Services { get; set; }
    }
}
