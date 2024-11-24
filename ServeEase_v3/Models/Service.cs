using System.ComponentModel.DataAnnotations;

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
        public byte[]? Image { get; set; }
        public int ProviderId { get; set; }
        public Provider Provider { get; set; }

        public List<int>? Brands { get; set; } = new List<int>();
        public ICollection<Brand> Brand;
        public ICollection<Booking> Bookings { get; set; }
    }
}
