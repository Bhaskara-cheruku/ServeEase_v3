namespace ServeEase_v3.ViewModels
{
    //public class ProviderAvailabilityViewModel
    //{
    //    public int ProviderId { get; set; }
    //    [Required(ErrorMessage = "Available date is required.")]
    //    public List<DateTime> AvailableDates { get; set; } = new List<DateTime>();
    //    [Required(ErrorMessage = "Maximum bookings are required.")]
    //    [Range(1, int.MaxValue, ErrorMessage = "Maximum bookings must be at least 1.")]
    //    public int MaxBookings { get; set; }
    //    public List<Availability> ExistingAvailabilities { get; set; } = new List<Availability>();
    //}
    public class ProviderAvailabilityViewModel
    {
        public int ProviderId { get; set; }

        [Required(ErrorMessage = "Please select at least one available date.")]
        public List<DateTime> AvailableDates { get; set; } = new List<DateTime>();

        [Required(ErrorMessage = "Maximum bookings are required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Maximum bookings must be at least 1.")]
        public int MaxBookings { get; set; }

        [Required(ErrorMessage = "Start time is required.")]
        public TimeSpan StartTime { get; set; }

        [Required(ErrorMessage = "End time is required.")]
        public TimeSpan EndTime { get; set; }

        public List<Availability> ExistingAvailabilities { get; set; } = new List<Availability>();
    }

}
