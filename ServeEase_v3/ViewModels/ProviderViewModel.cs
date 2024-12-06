namespace ServeEase_v3.ViewModels
{
    public class ProviderViewModel
    {
        public string UserId { get; set; }
        public string BusinessName { get; set; }
        public bool IsApproved { get; set; }
        public TimeSpan StartWorkingHour { get; set; }
        public TimeSpan EndWorkingHour { get; set; }
    }

    //public class ServiceViewModel
    //{
    //    public int ServiceId { get; set; }
    //    public int ProviderId { get; set; }
    //    public string ServiceName { get; set; }
    //    public string Category { get; set; }
    //    public string Description { get; set; }
    //    public decimal Price { get; set; }
    //    public IFormFile Image { get; set; }
    //    public List<BrandViewModel>? Brands { get; set; }
    //    public List<int>? SelectedBrands { get; set; } = new List<int>();
    //    public IEnumerable<Review>? Reviews { get; set; }
    //}



    public class ServiceViewModel
    {
        public int ServiceId { get; set; }
        public int ProviderId { get; set; }

        [Required]
        public string ServiceName { get; set; }

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than zero.")]
        public decimal Price { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = "Original price must be greater than zero.")]
        public decimal? OriginalPrice { get; set; }

        [Required]
        public string Category { get; set; }

        public string Description { get; set; }

        public IFormFile Image { get; set; }  // For image upload

        [Range(0.01, 24.00, ErrorMessage = "Estimated duration must be between 0.01 and 24 hours.")]
        public decimal EstimatedDurationInHours { get; set; } // Approx. time required for the service

        public string ServiceRadius { get; set; } // Defines the service area/radius (e.g., "5 km", "City-wide")

        public string ExperienceDetails { get; set; }
        public List<int>? SelectedBrands { get; set; } = new List<int>();  // List of selected brand IDs

        public List<BrandViewModel>? Brands { get; set; }  // List of brands for selection in the view

        public IEnumerable<Review>? Reviews { get; set; }  // Reviews for this service (optional)

    }



}
