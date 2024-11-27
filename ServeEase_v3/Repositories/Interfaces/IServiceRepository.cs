using ServeEase_v3.Models;

namespace ServeEase_v3.Repositories.Interfaces
{
    public interface IServiceRepository
    {
        Task<List<string>> GetDistinctCategoriesAsync();
        Task<List<Service>> GetServicesAsync(string category, string query);
        Task<Service> GetServiceWithProviderAsync(int id);
        Task<List<DateTime>> GetAvailableDatesAsync(int providerId);
        Task<Service> GetServiceAsync(int serviceId);
        Task<bool> IsServiceAvailableAsync(int providerId, DateTime date);
        Task<IEnumerable<Service>> GetAllServicesAsync();
        Task<List<Booking>> GetUserBookingsAsync(string userId);
        Task UpdateBookingsAsync(List<Booking> bookings);
        Task<Booking> GetBookingByIdAsync(int bookingId);
        Task UpdateBookingAsync(Booking booking);

        void AddReview(Review review);
    }
}
