namespace ServeEase_v3.Models
{
    public class Slot
    {
        public int SlotId { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public bool IsBooked { get; set; } = false;
        public int AvailabilityId { get; set; }
        public Availability Availability { get; set; }
    }
}
