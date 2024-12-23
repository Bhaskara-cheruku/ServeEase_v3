namespace ServeEase_v3.Services.Interfaces
{
    public interface IProviderService
    {
        Task<int> RegisterProviderAsync(ProviderViewModel model);
        
        Task<ProviderDashboardViewModel> GetProviderDashboardAsync(int providerId);
       

        List<Availability> GetExistingAvailabilities(int providerId);
        Task ManageAvailabilityAsync(ProviderAvailabilityViewModel model, string availableDates);
        Task DeleteAvailabilityAsync(int id);

        List<ProviderBookingsViewModel> GetTodayBookings(int providerId);
        List<ProviderBookingsViewModel> GetBookingHistory(int providerId);
        Task<List<Slot>> GetAvailableSlotsAsync(int providerId, DateTime date, TimeSpan serviceDuration);
        Task<Slot> BookSlotAsync(int slotId);
        Task<Provider> GetProviderByUserId(string UserId);
    }
}
