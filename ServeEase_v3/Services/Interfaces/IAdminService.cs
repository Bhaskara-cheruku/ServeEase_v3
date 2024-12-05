namespace ServeEase_v3.Services.Interfaces
{
    public interface IAdminService
    {
        Task<List<Provider>> GetPendingProviders();
        Task ApproveProvider(int ProviderId);
    }
}
