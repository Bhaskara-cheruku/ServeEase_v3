using ServeEase_v3.Models;

namespace ServeEase_v3.Repositories.Interfaces
{
    public interface IServiceRepository
    {
        Task<List<string>> GetDistinctCategoriesAsync();
        Task<List<Service>> GetServicesAsync(string category, string query);
        Task<Service> GetServiceWithProviderAsync(int id);
        Task<List<DateTime>> GetAvailableDatesAsync(int providerId);
        Task<bool> IsServiceAvailableAsync(int providerId, DateTime date);
        Task<IEnumerable<Service>> GetAllServicesAsync();
        Task<List<Booking>> GetUserBookingsAsync(string userId);
        Task UpdateBookingsAsync(List<Booking> bookings);
        Task<Booking> GetBookingByIdAsync(int bookingId);
        Task UpdateBookingAsync(Booking booking);

        void AddReview(Review review);
        Task<User> GetUserAsync(string userId);
        //Task<UserAddress> GetAddressAsync(int AddresId);
        Task<List<Slot>> GetAvailableSlotsAsync(int ServiceId,DateTime ServiceDate);
        Task UpdateUserAsync(User user);
        Task AddUserAddressAsync(UserAddress address);

        void StoreOtp(int bookingId, string otp);
        string RetrieveOtp(int bookingId);
        void RemoveOtp(int bookingId);
    }
}
