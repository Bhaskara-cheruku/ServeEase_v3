namespace ServeEase_v3.ViewModels
{
    public class ProviderDashboardViewModel
    {
        public int ProviderId { get; set; }
        public string UserId { get; set; }
        public string Username { get; set; }
        public string BusinessName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public bool IsApproved { get; set; }
        public List<ServiceViewModel> Services { get; set; }
    }
}
