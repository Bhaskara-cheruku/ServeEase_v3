using ServeEase_v3.Models;

namespace ServeEase_v3.Repositories.Interfaces
{
    public interface IServiceRepository
    {
        Task<List<string>> GetDistinctCategoriesAsync();
        Task<List<Service>> GetAllServices();
        void StoreOtp(int bookingId, string otp);
        string RetrieveOtp(int bookingId);
        void RemoveOtp(int bookingId);
        Task<Service> GetServiceAsync(int serviceId);
        Task SaveChangesAsync();
        Task AddServiceAsync(Service service);
        Task<Service> GetServiceByNameAsync(string serviceName);
        Task<Service> GetServiceWithBookingsAsync(int serviceId);
        Task RemoveService(Service service);
        Task UpdateServiceAsync(Service service);
        Task<List<Service>> GetPopularServicesAsync();
    }
}
