namespace ServeEase_v3.ViewModels
{
    public class ProviderBookingsViewModel
    {
        public int BookingId { get; set; }
        public string ServiceName { get; set; }
        public string CustomerName { get; set; }
        public string CustomerContact { get; set; }
        public string CustomerEmail { get; set; }
        public string CustomerPhone {  get; set; }
        public UserAddress CustomerAddress {  get; set; }
        public DateTime BookingDate { get; set; }
        public DateTime ServiceDate { get; set; }
        public int ProviderId {  get; set; }
        public bool IsServiceStarted { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }

    }
}
