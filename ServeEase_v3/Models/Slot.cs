namespace ServeEase_v3.Models
{
    public class Slot
    {
        public int Id { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public bool IsBooked { get; set; } = false;
        public int AvailabilityId { get; set; }
        public Availability? Availability { get; set; }
    }


}
