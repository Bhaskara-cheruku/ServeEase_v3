namespace ServeEase_v3.Models
{
    public class Availability
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Provider ID is required.")]
        public int ProviderId { get; set; }

        [Required(ErrorMessage = "Provider details are required.")]
        public Provider Provider { get; set; }

        [Required(ErrorMessage = "Available date is required.")]
        public DateTime AvailableDate { get; set; }

        [Required(ErrorMessage = "Maximum bookings are required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Maximum bookings must be at least 1.")]
        public int MaxBookings { get; set; }
        public List<Slot> Slots { get; set; } = new List<Slot>();
    }
}
