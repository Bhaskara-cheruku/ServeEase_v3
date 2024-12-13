namespace ServeEase_v3.Repositories.Interfaces
{
    public interface IBookingRepository
    {
        Task<List<Booking>> GetUserBookingsAsync(string userId);
        Task UpdateBookingsAsync(List<Booking> bookings);
        Task<Booking> GetBookingByIdAsync(int bookingId);
        Task UpdateBookingAsync(Booking booking);
        Task AddBookingAsync(Booking booking);
        Task<List<DateTime>> GetAvailableDatesAsync(int providerId);

        Task<List<Slot>> GetAvailableSlotsAsync(int ServiceId, DateTime ServiceDate);
        Task<bool> IsServiceAvailableAsync(int providerId, DateTime date);
        bool HasConfirmedBookings(Service service);



        //provider

        List<ProviderBookingsViewModel> GetTodayBookings(int providerId);
        List<ProviderBookingsViewModel> GetBookingHistory(int providerId);
        Task<List<Slot>> GetSlotsByProviderIdAsync(int providerId, DateTime date);
        Task AddSlotsAsync(List<Slot> slots);
        Task UpdateSlotsAsync(List<Slot> slot);
        Task UpdateSlotAsync(Slot slot);
        Task<Slot> GetSlotByIdAsync(int slotId);
        Task<List<Slot>> GetSlotByAvailabilityId(int availabilityId);








    }
}
