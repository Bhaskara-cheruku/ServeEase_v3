using ServeEase_v3.Models;

namespace ServeEase_v3.Repositories.Interfaces
{
    public interface IProviderRepository
    {
        Task AddProviderAsync(Provider provider);
        Task<List<BrandViewModel>> GetAllBrandsAsync();
        //Task AddServiceAsync(Service service);
        //Task<Service> GetServiceByNameAsync(string serviceName);
        Task<Provider> GetProviderWithServicesAsync(int providerId);
        Task<Provider> GetProviderByUserId(string UserId);
        //Task<Service> GetServiceWithBookingsAsync(int serviceId);
        //bool HasConfirmedBookings(Service service);
        //Task RemoveService(Service service);
        //Task UpdateServiceAsync(Service service);
        Task RemoveProviderFromCacheAsync(int providerId);
        Task<List<Review>> GetReviewsByServiceIdAsync(int serviceId);
        Task<List<Brand>> GetBrandsByIdsAsync(IEnumerable<int> brandIds);
        //List<Availability> GetAvailabilitiesByProviderId(int providerId);
        //Task<Availability> GetAvailabilityByIdAsync(int id);
        //Task<Availability> GetAvailabilityAsync(int providerId, DateTime availableDate);
        //Task AddAvailabilityAsync(Availability availability);
        //Task UpdateAvailabilityAsync(Availability availability);
        //Task DeleteAvailabilityAsync(int id);
        //List<ProviderBookingsViewModel> GetTodayBookings(int providerId);
        //List<ProviderBookingsViewModel> GetBookingHistory(int providerId);
        //Task<List<Slot>> GetSlotsByProviderIdAsync(int providerId, DateTime date);
        //Task AddSlotsAsync(List<Slot> slots);
        //Task UpdateSlotsAsync(List<Slot> slot);
        //Task UpdateSlotAsync(Slot slot);

        //Task<Slot> GetSlotByIdAsync(int slotId);
        //Task<List<Slot>> GetSlotByAvailabilityId(int availabilityId);
        Task SaveAsync();
    }
}
