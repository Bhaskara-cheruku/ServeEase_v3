namespace ServeEase_v3.Services.Interfaces
{
    public interface IServiceManagementService
    {
        Task<List<Service>> GetAllServicesAsync();
        Task<ServiceViewModel> GetServiceViewModelAsync(int providerId);
        Task AddServiceAsync(ServiceViewModel model);
        Task<byte[]> GetServiceImageAsync(string serviceName);
        Task<ICollection<Service>> GetServicesByProviderIdAsync(int providerId);
        Task<(bool Success, string ErrorMessage, int ProviderId)> DeleteServiceAsync(int serviceId);
        Task<(bool Success, string ErrorMessage)> UpdateServiceAsync(ServiceViewModel updatedService);
        Task<ServiceViewModel> GetServiceByIdAsync(int ProviderId, int ServiceId);
    }
}
