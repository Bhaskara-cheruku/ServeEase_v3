namespace ServeEase_v3.Models
{
    public class Booking
    {
        public int Id { get; set; }
        public int ServiceId { get; set; }
        public int SlotId {  get; set; }
        public Service Service { get; set; }
        public DateTime BookingDate { get; set; }
        public string UserId { get; set; } // Assuming UserId i s a string
        public User user { get; set; }
        public BookingStatus Status { get; set; } // e.g., Pending, Confirmed, Completed
        public bool IsCanceled { get; set; } = false;
        public string CancellationReason { get; set; }
        public DateTime? CanceledAt { get; set; }
        public UserAddress BookingAddress { get; set; }
        public bool IsServiceStarted { get; set; }
    }
}
