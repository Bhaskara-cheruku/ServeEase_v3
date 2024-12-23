using ServeEase_v3.Models;

namespace ServeEase_v3.Repositories.Interfaces
{
    public interface IProviderRepository
    {
        Task AddProviderAsync(Provider provider);
        Task<List<BrandViewModel>> GetAllBrandsAsync();
        Task<Provider> GetProviderWithServicesAsync(int providerId);
        Task<Provider> GetProviderByUserId(string UserId);
        Task RemoveProviderFromCacheAsync(int providerId);
        Task<List<Review>> GetReviewsByServiceIdAsync(int serviceId);
        Task<List<Brand>> GetBrandsByIdsAsync(IEnumerable<int> brandIds);

        Task SaveAsync();
    }
}
