namespace ServeEase_v3.Repositories.Interfaces
{
    public interface IAdminRepository
    {
        Task<AdminDashboardViewModel> GetAllUsers();
        Task<List<Provider>> GetPendingProviders();
        Task ApproveProvider(int ProviderId);
        Task<List<Service>> GetApprovedServicesAsync();
        Task<Service> GetServiceByIdAsync(int serviceId);
        Task<bool> UpdateServiceAsync(Service service);
        Task<AdminDashboardViewModel> GetFilteredUsersAndProvidersAsync(string searchTerm);
        Task<User> FindUserByIdAsync(string userId);
        Task<bool> UpdateUserStatus(User user);
        Task<Provider> GetProviderWithUserAsync(int providerId);
        Task<bool> UpdateProviderStatus(Provider provider);
        Task<List<Booking>> UserBookings(string userId);
        Task<List<Service>> GetProviderBookings(string userId);
        Task<IEnumerable<Booking>> GetRecentBookingsAsync();
        Task<int> GetTotalBookingsAsync();
        Task<decimal?> GetTotalRevenueAsync();
        Task<int> GetTotalUsersAsync();
    }
}
