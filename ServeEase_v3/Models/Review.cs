namespace ServeEase_v3.Models
{
    public class Review
    {
        public int Id { get; set; }
        public int BookingId { get; set; }
        public int ServiceId { get; set; }
        public string ReviewText { get; set; }
        public int Rating { get; set; }
        
        public DateTime ReviewedOn { get; set; }
        public string UserName {  get; set; }

    }
}
