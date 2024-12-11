namespace ServeEase_v3.ViewModels
{
    public class BookingViewModel
    {
        public Service service { get; set; }
        public List<DateTime> AvailableDates { get; set; } = new List<DateTime>();
        public List<TimeSpan> AvailableSlots { get; set; }
        public DateTime? BookingDate { get; set; }
        public DateTime? SelectedDate { get; set; }
        public List<Review>? reviews { get; set; }
    }
}
