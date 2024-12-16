using ServeEase_v3.Custom_Data_Annotations;
namespace ServeEase_v3.ViewModels
{
    public class ProviderViewModel
    {
        public string UserId { get; set; }
        [Required(ErrorMessage = "Business Name is required.")]
        [RegularExpression(@"^[A-Z].*", ErrorMessage = "Business Name must start with a capital letter.")]
        public string BusinessName { get; set; }
        public bool IsApproved { get; set; }
        [Required(ErrorMessage = "Start Working Hour is required.")]
        [DataType(DataType.Time, ErrorMessage = "Please enter a valid time for Start Working Hour.")]
        public TimeSpan StartWorkingHour { get; set; }
        [Required(ErrorMessage = "End Working Hour is required.")]
        [DataType(DataType.Time, ErrorMessage = "Please enter a valid time for End Working Hour.")]
        [EndTimeAfterStartTime("StartWorkingHour", ErrorMessage = "End Working Hour must be later than Start Working Hour.")]
        public TimeSpan EndWorkingHour { get; set; }
    }


    public class ServiceViewModel
    {
        public int ServiceId { get; set; }

        public int ProviderId { get; set; }

        [Required(ErrorMessage = "Service name is required.")]
        [StringLength(100, ErrorMessage = "Service name cannot exceed 100 characters.")]
        [RegularExpression(@"^[A-Z].*", ErrorMessage = "Service Name must start with a capital letter.")]

        public string ServiceName { get; set; }

        [Required(ErrorMessage = "Price is required.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than zero.")]
        public decimal Price { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = "Original price must be greater than zero.")]
        public decimal? OriginalPrice { get; set; }

        [Required(ErrorMessage = "Category is required.")]
        [StringLength(50, ErrorMessage = "Category cannot exceed 50 characters.")]
        public string Category { get; set; }

        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters.")]
        public string Description { get; set; }

        public IFormFile? Image { get; set; }

        [Required(ErrorMessage = "Estimated duration is required.")]
        [Range(0.01, 24.00, ErrorMessage = "Estimated duration must be between 0.01 and 24 hours.")]
        public decimal EstimatedDurationInHours { get; set; }

        [Required(ErrorMessage = "Service radius is required.")]
        [StringLength(50, ErrorMessage = "Service radius cannot exceed 50 characters.")]
        public string ServiceRadius { get; set; }

        [Required(ErrorMessage = "Experience details are required.")]
        [StringLength(200, ErrorMessage = "Experience details cannot exceed 200 characters.")]
        public string ExperienceDetails { get; set; }
        public bool IsActive { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public List<int>? SelectedBrands { get; set; } = new List<int>();

        public List<BrandViewModel>? Brands { get; set; }

        public IEnumerable<Review>? Reviews { get; set; }
    }



}
