using System.ComponentModel.DataAnnotations;

namespace ServeEase_v3.Models
{
    public class Provider
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public User User { get; set; }

        [Required]
        public string BusinessName { get; set; }
        public bool IsApproved { get; set; } = false;
        public ICollection<Service> Services { get; set; }
        public ICollection<Brand> Brands { get; set; } = new List<Brand>();
    }
}
