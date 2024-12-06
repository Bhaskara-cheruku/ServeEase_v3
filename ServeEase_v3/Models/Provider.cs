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

        [Required(ErrorMessage = "Start working hour is required.")]
        public TimeSpan StartWorkingHour { get; set; }

        [Required(ErrorMessage = "End working hour is required.")]
        public TimeSpan EndWorkingHour { get; set; }
        public ICollection<Availability>? Availabilities { get; set; }
        public ICollection<Service> Services { get; set; }
        public ICollection<Brand> Brands { get; set; } = new List<Brand>();
    }
}
