namespace ServeEase_v3.ViewModels
{
    public class ProviderViewModel
    {
        public string UserId { get; set; }
        public string BusinessName { get; set; }
        public bool IsApproved { get; set; }
    }

    public class ServiceViewModel
    {
        public int ServiceId { get; set; }
        public int ProviderId { get; set; }
        public string ServiceName { get; set; }
        public string Category { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public IFormFile Image { get; set; }
        public List<BrandViewModel>? Brands { get; set; }
        public List<int>? SelectedBrands { get; set; } = new List<int>();
        public IEnumerable<Review>? Reviews { get; set; }

    }
}
