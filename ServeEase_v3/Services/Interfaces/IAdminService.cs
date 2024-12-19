namespace ServeEase_v3.Services.Interfaces
{
    public interface IAdminService
    {
        Task<List<Provider>> GetPendingProviders();
        Task<bool> ToggleServiceStatusAsync(int serviceId, bool isActive, string reason);
        Task ApproveProvider(int ProviderId);
        Task RejectProviderAsync(RejectProviderViewModel model);
        Task<AdminDashboardViewModel> GetDashboardDataAsync();
        Task<List<ServiceAdminViewModel>> GetServicesAsync();
        Task<bool> UpdatePriceAsync(int serviceId, string actionType, decimal adjustmentValue);
        Task<AdminDashboardViewModel> GetFilteredUsersAndProvidersAsync(string searchTerm);
        Task<bool> ToggleUserBlockStatusAsync(string userId, string reason);
        Task<bool> ToggleProviderBlockStatusAsync(int providerId, string adminEmail);
        Task<List<Booking>> GetUserBookingsAsync(string userId);
        Task<List<Service>> GetProviderBookings(string UserId);
        //Task<bool> contactAdmin(string name, string email, string message, string userId);



        Task<IEnumerable<Booking>> GetRecentBookingsAsync();
        Task<int> GetTotalBookingsAsync();
        Task<decimal?> GetTotalRevenueAsync();
        Task<int> GetTotalUsersAsync();
    }
}
