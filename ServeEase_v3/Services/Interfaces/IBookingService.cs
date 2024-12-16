namespace ServeEase_v3.Services.Interfaces
{
    public interface IBookingService
    {
        Task<List<string>> GetCategoriesAsync();
        Task<List<Service>> GetServicesAsync(string category, string query, decimal? minPrice, decimal? maxPrice, string sortBy, string location, int? radius);
        Task<BookingViewModel> GetServiceDetailsAsync(int id);
        Task<bool> IsServiceAvailableAsync(int providerId, DateTime date);
        Task<List<Booking>> GetMyBookingsAsync(string userId);
        Task MarkCompletedBookingsAsync(List<Booking> bookings);
        Task<bool> CancelBookingAsync(int bookingId, string cancellationReason);
        Task<RescheduleViewModel> GetRescheduleViewModelAsync(int bookingId);
        Task<bool> RescheduleBookingAsync(RescheduleViewModel model);
        Task<Service> GetRebookingService(int ServiceId);
        Task<List<Slot>> GetSlotsbyIdAsync(List<CartItemViewModel> model);
        Task<string> GenerateAndSendOtpAsync(int bookingId, string customerEmail);
        Task<bool> VerifyOtp(int bookingId, string enteredOtp);
        Task EndService(int bookingId);

    }
}
