namespace ServeEase_v3.Services
{
    public class AdminService:IAdminService
    {
        private readonly IAdminRepository _adminRepository;

        public AdminService(IAdminRepository adminRepository)
        {
            _adminRepository = adminRepository;
        }

        public async Task<List<Provider>> GetPendingProviders( )
        {
            return await _adminRepository.GetPendingProviders();
        }
        public async Task ApproveProvider(int ProviderId)
        {
           await _adminRepository.ApproveProvider(ProviderId);
        }
    }
}
