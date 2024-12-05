namespace ServeEase_v3.Repositories.Interfaces
{
    public interface IAdminRepository
    {
        Task<List<User>> GetAllUsers();
        Task<List<Provider>> GetPendingProviders();
        Task ApproveProvider(int ProviderId);
    }
}
