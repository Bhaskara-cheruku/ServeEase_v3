//namespace ServeEase_v3.Models
//{
//    public class Service
//    {
//        public int Id { get; set; }
//        [Required]
//        public string ServiceName { get; set; }

//        [Required]
//        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than zero.")]
//        public decimal Price { get; set; }
//        [Required]
//        [Range(0.01, double.MaxValue, ErrorMessage = "Original price must be greater than zero.")]
//        public decimal? OriginalPrice { get; set; }
//        public string Category { get; set; }
//        public string Description { get; set; }
//        public byte[]? Image { get; set; }
//        public int ProviderId { get; set; }
//        public Provider Provider { get; set; }

//        public List<int>? Brands { get; set; } = new List<int>();
//        public ICollection<Brand> Brand;
//        public ICollection<Booking>? Bookings { get; set; }
//    }
//}


namespace ServeEase_v3.Models
{
    public class Service
    {
        public int Id { get; set; }

        [Required]
        public string ServiceName { get; set; }

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than zero.")]
        public decimal Price { get; set; }

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Original price must be greater than zero.")]
        public decimal? OriginalPrice { get; set; }

        public string Category { get; set; }

        public string Description { get; set; }
        public bool IsActive { get; set; }

        public byte[]? Image { get; set; }

        public int ProviderId { get; set; }

        public Provider Provider { get; set; }

        public List<int>? Brands { get; set; } = new List<int>();

        public ICollection<Brand> Brand { get; set; }

        public ICollection<Booking>? Bookings { get; set; }

        // New fields added as per your requirement
        [Range(0.01, 24.00, ErrorMessage = "Estimated duration must be between 0.01 and 24 hours.")]
        public decimal EstimatedDurationInHours { get; set; } // Approx. time required for the service

        public string ServiceRadius { get; set; } // Defines the service area/radius (e.g., "5 km", "City-wide")

        public string ExperienceDetails { get; set; } // Years of experience or specializations (e.g., "5 years in plumbing")

        public double Latitude { get; set; }
        public double Longitude { get; set; }
    }
}

