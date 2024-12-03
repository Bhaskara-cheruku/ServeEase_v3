namespace ServeEase_v3.ViewModels
{
    public class ProviderBookingsViewModel
    {
        public int BookingId { get; set; }
        public string ServiceName { get; set; }
        public string CustomerName { get; set; }
        public string CustomerContact { get; set; }
        public DateTime BookingDate { get; set; }
        public DateTime ServiceDate { get; set; }
    }
}
