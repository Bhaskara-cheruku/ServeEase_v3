namespace ServeEase_v3.Models
{
    public class ProviderViewModel
    {
        public string UserId { get; set; }
        public string BusinessName { get; set; }
        public bool IsApproved { get; set; }
    }

    public class ServiceViewModel
    {
        public int ProviderId { get; set; }
        public string ServiceName { get; set; }
        public decimal Price { get; set; }
    }
}
