using ServeEase_v3.Models;

namespace ServeEase_v3.Services.Interfaces
{
    public interface IBookingService
    {
        Task<List<string>> GetCategoriesAsync();
        Task<List<Service>> GetServicesAsync(string category, string query);
        Task<BookingViewModel> GetServiceDetailsAsync(Service service);
        Task<bool> IsServiceAvailableAsync(int providerId, DateTime date);
        Task<List<Booking>> GetMyBookingsAsync(string userId);
        Task MarkCompletedBookingsAsync(List<Booking> bookings);
    }
}
