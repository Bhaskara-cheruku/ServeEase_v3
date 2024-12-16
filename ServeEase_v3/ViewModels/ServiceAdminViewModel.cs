namespace ServeEase_v3.ViewModels
{
    public class ServiceAdminViewModel
    {
        public int Id { get; set; }

        public string ServiceName { get; set; }
        public decimal Price { get; set; }
        public decimal? OriginalPrice { get; set; }
        public string ProviderName { get; set; }
        public string BusinessName { get; set; }

        public bool IsActive { get; set; }
    }
}
