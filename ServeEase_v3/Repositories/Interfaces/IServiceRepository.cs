using ServeEase_v3.Models;

namespace ServeEase_v3.Repositories.Interfaces
{
    public interface IServiceRepository
    {
        Task<List<string>> GetDistinctCategoriesAsync();
        Task<List<Service>> GetServicesAsync(string category, string query, decimal? minPrice, decimal? maxPrice, string sortBy, string location, int? radius);
        Task<Service> GetServiceWithProviderAsync(int id);
        Task<IEnumerable<Service>> GetAllServicesAsync();
        void StoreOtp(int bookingId, string otp);
        string RetrieveOtp(int bookingId);
        void RemoveOtp(int bookingId);
        Task<Service> GetServiceAsync(int serviceId);
        Task SaveChangesAsync();



        //Task<bool> AddAddressAsync(UserAddress address);
        //Task<UserAddress> GetAddressAsync(string userId, int id);
        //Task<List<UserAddress>> GetUserAddressesAsync(string userId);
        //Task<bool> DeleteAddressAsync(UserAddress address);
        //Task<List<DateTime>> GetAvailableDatesAsync(int providerId);
        //Task<bool> IsServiceAvailableAsync(int providerId, DateTime date);
        //Task<List<Booking>> GetUserBookingsAsync(string userId);
        //Task UpdateBookingsAsync(List<Booking> bookings);
        //Task<Booking> GetBookingByIdAsync(int bookingId);
        //Task UpdateBookingAsync(Booking booking);
        //void AddReview(Review review);
        //Task<User> GetUserAsync(string userId);
        //Task<UserAddress> GetAddressAsync(int AddresId);
        //Task<List<Slot>> GetAvailableSlotsAsync(int ServiceId,DateTime ServiceDate);
        //Task UpdateUserAsync(User user);
        //Task AddUserAddressAsync(UserAddress address);



        //Provider Related Methods
        Task AddServiceAsync(Service service);

        Task<Service> GetServiceByNameAsync(string serviceName);
        Task<Service> GetServiceWithBookingsAsync(int serviceId);
        Task RemoveService(Service service);
        Task UpdateServiceAsync(Service service);
    }
}
