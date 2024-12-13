namespace ServeEase_v3.Repositories.Interfaces
{
    public interface IAvailabilityRepository
    {
        
        List<Availability> GetAvailabilitiesByProviderId(int providerId);
        Task<Availability> GetAvailabilityByIdAsync(int id);
        Task<Availability> GetAvailabilityAsync(int providerId, DateTime availableDate);
        Task AddAvailabilityAsync(Availability availability);
        Task UpdateAvailabilityAsync(Availability availability);
        Task DeleteAvailabilityAsync(int id);
    }
}
