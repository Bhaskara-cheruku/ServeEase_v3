namespace ServeEase_v3.Models
{
    public class Cart
    {
        public int Id { get; set; } 
        public string UserId { get; set; } 
        public int ServiceId { get; set; } 
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1.")]
       
        public DateTime AddedDate { get; set; } 

        public Service service { get; set; }
        public DateTime ServiceDate { get; set; }

        public int SlotId { get; set; }

    }
}
