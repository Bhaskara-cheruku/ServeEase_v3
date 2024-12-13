namespace ServeEase_v3.Services.Interfaces
{
    public interface IProviderService
    {
        Task<int> RegisterProviderAsync(ProviderViewModel model);
        //Task<ServiceViewModel> GetServiceViewModelAsync(int providerId);
        //Task AddServiceAsync(ServiceViewModel model);
        //Task<byte[]> GetServiceImageAsync(string serviceName);
        Task<ProviderDashboardViewModel> GetProviderDashboardAsync(int providerId);
        //Task<ICollection<Service>> GetServicesByProviderIdAsync(int providerId);
        //Task<(bool Success, string ErrorMessage, int ProviderId)> DeleteServiceAsync(int serviceId);
        //Task<(bool Success, string ErrorMessage)> UpdateServiceAsync(ServiceViewModel updatedService);

        //Task<ServiceViewModel> GetServiceByIdAsync(int ProviderId,int ServiceId);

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
