namespace ServeEase_v3.Models
{
    public class Availability
    {
        public int Id { get; set; }
        public int ProviderId { get; set; }
        public Provider Provider { get; set; }
        public DateTime AvailableDate { get; set; }
        public int MaxBookings { get; set; }
    }
}
