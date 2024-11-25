using Microsoft.AspNetCore.Identity;

namespace ServeEase_v3.Models
{
    public class User : IdentityUser
    {
        public string Gender { get; set; }
        public string Street { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string PostalCode { get; set; }
        public string Language { get; set; }
        public string Country { get; set; }
        public byte[]? Photo { get; set; }
        public bool IsBlocked { get; set; } =  false;
        public ICollection<Booking>? Bookings { get; set; }
    }
}
