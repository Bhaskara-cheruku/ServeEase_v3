namespace ServeEase_v3.Models
{
    public class BookingViewModel
    {
        public Service service  { get; set; }
        public List<DateTime> AvailableDates { get; set; } = new List<DateTime>();
        public DateTime? BookingDate { get; set; }
        public DateTime? SelectedDate { get; set; }
    }
}
