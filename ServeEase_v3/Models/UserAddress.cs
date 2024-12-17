//namespace ServeEase_v3.Models
//{
//    public class UserAddress
//    {
//        public int Id { get; set; }
//        public string UserId { get; set; }  // Foreign key to AspNetUsers
//        public string AddressLine1 { get; set; }
//        public string AddressLine2 { get; set; }
//        public string City { get; set; }
//        public string State { get; set; }
//        [RegularExpression(@"^\d{6}$", ErrorMessage = "Invalid pincode format. It should be a 6-digit number.")]

//        public string PostalCode { get; set; }
//        public bool IsPrimary { get; set; }  // Optionally mark one address as the default

//        public virtual User User { get; set; }
//    }

//}



using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ServeEase_v3.Models
{
    public class UserAddress
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "User ID is required.")]
        public string UserId { get; set; }  // Foreign key to AspNetUsers

        [Required(ErrorMessage = "Address Line 1 is required.")]
        [StringLength(100, ErrorMessage = "Address Line 1 cannot exceed 100 characters.")]
        public string AddressLine1 { get; set; }

        [StringLength(100, ErrorMessage = "Address Line 2 cannot exceed 100 characters.")]
        public string AddressLine2 { get; set; }

        [Required(ErrorMessage = "City is required.")]
        [StringLength(50, ErrorMessage = "City cannot exceed 50 characters.")]
        public string City { get; set; }

        [Required(ErrorMessage = "State is required.")]
        [StringLength(50, ErrorMessage = "State cannot exceed 50 characters.")]
        public string State { get; set; }

        [Required(ErrorMessage = "Postal Code is required.")]
        [RegularExpression(@"^\d{6}$", ErrorMessage = "Invalid pincode format. It should be a 6-digit number.")]
        public string PostalCode { get; set; }

        public string Latitude { get; set; }
        public string Longitude { get; set; }

        public bool IsPrimary { get; set; }  

        [ForeignKey("UserId")]
        public virtual User User { get; set; }
    }
}

