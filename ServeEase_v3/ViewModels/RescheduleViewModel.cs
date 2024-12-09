namespace ServeEase_v3.ViewModels
{
    public class RescheduleViewModel
    {
        public int BookingId { get; set; }
        public string ServiceName { get; set; }
        public List<DateTime>? AvailableDates { get; set; } = new List<DateTime>();
        public DateTime? SelectedDate { get; set; }
        public List<Slot> AvailableSlots { get; set; }
        public int SelectedSlotId {  get; set; }
    }
}
