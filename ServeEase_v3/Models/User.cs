using System.Text.Json;
using System.Text.Json.Serialization;
namespace ServeEase_v3.Models
{
    public class User : IdentityUser
    {
        [Required(ErrorMessage = "Gender is required.")]
        public string Gender { get; set; }
        [StringLength(100, ErrorMessage = "Street name cannot exceed 100 characters.")]
        public string Street { get; set; }
        [Required(ErrorMessage = "City is required.")]
        [StringLength(50, ErrorMessage = "City name cannot exceed 50 characters.")]
        public string City { get; set; }

        [Required(ErrorMessage = "State is required.")]
        [StringLength(50, ErrorMessage = "State name cannot exceed 50 characters.")]
        public string State { get; set; }

        [Required(ErrorMessage = "Postal code is required.")]
        [RegularExpression(@"^\d{6}$", ErrorMessage = "Invalid pincode format. It should be a 6-digit number.")]
        public string PostalCode { get; set; }
        [Required(ErrorMessage = "Language is required.")]
        public string Language { get; set; }
        [Required(ErrorMessage = "Country is required.")]
        public string Country { get; set; }

        public byte[]? Photo { get; set; }
        public bool IsBlocked { get; set; } =  false;
        public ICollection<Booking>? Bookings { get; set; }

        [Required(ErrorMessage = "Phone number is required.")]
        [RegularExpression(@"^\d{10}$", ErrorMessage = "Phone number must be exactly 10 digits.")]
        public override string PhoneNumber { get; set; }

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email address.")]
        public override string Email { get; set; }

        [JsonIgnore]
        public virtual ICollection<UserAddress> Addresses { get; set; }
    }
}
