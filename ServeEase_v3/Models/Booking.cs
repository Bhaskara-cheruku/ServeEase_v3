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

        [Required(ErrorMessage = "Address Line 1 is required.")]
        [StringLength(100, ErrorMessage = "Address Line 1 cannot exceed 100 characters.")]
        public string AddressLine1Snapshot { get; set; }

        [StringLength(100, ErrorMessage = "Address Line 2 cannot exceed 100 characters.")]
        public string AddressLine2Snapshot { get; set; }

        [Required(ErrorMessage = "City is required.")]
        [StringLength(50, ErrorMessage = "City cannot exceed 50 characters.")]
        public string CitySnapshot { get; set; }

        [Required(ErrorMessage = "State is required.")]
        [StringLength(50, ErrorMessage = "State cannot exceed 50 characters.")]
        public string StateSnapshot { get; set; }

        [Required(ErrorMessage = "Postal Code is required.")]
        [RegularExpression(@"^\d{6}$", ErrorMessage = "Invalid pincode format. It should be a 6-digit number.")]
        public string PostalCodeSnapshot { get; set; }

        public string LatitudeSnapshot { get; set; }
        public string LongitudeSnapshot { get; set; }


    }
}
