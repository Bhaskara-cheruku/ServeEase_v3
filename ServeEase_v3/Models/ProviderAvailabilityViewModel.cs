namespace ServeEase_v3.Models
{
    public class ProviderAvailabilityViewModel
    {
        public int ProviderId { get; set; }
        public List<DateTime> AvailableDates { get; set; } = new List<DateTime>();
        public int MaxBookings { get; set; }
        public List<Availability> ExistingAvailabilities { get; set; } = new List<Availability>();
    }
}
