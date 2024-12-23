using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using ServeEase_v3.Models;

namespace ServeEase_v3.Repositories
{
    public class ProviderRepository : CommonRepository<Provider>, IProviderRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly IMemoryCache _cache;
        public ProviderRepository(ApplicationDbContext context, IMemoryCache cache):base(context,cache)
        {
            _context = context;
            _cache = cache;
        }

        public async Task AddProviderAsync(Provider provider)
        {
            _context.Add(provider);
            await _context.SaveChangesAsync();
        }
        public async Task<List<BrandViewModel>> GetAllBrandsAsync()
        {
            return await _context.Brands
                .Select(b => new BrandViewModel
                {
                    BrandId = b.Id,
                    BrandName = b.Name
                })
                .ToListAsync();
        }

       
        private static ICollection<Service> providerServices = null;
        public async Task<Provider> GetProviderWithServicesAsync(int providerId)
        {
            if (!_cache.TryGetValue($"ProviderWithServices_{providerId}", out Provider cachedProvider))
            {
                var provider = await _context.Providers
                    .Include(p => p.Services) 
                    .FirstOrDefaultAsync(p => p.Id == providerId);

                if (provider == null)
                {
                    return null; 
                }

                _cache.Set($"ProviderWithServices_{providerId}", provider, new MemoryCacheEntryOptions
                {
                    SlidingExpiration = TimeSpan.FromMinutes(10), 
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30) // Absolute expiration
                });

                return provider; 
            }
            return cachedProvider;

        }
        public async Task<Provider> GetProviderByUserId(string UserId){

            return await _context.Providers.FirstOrDefaultAsync(p => p.User.Id == UserId);
        }



        

        public async Task RemoveProviderFromCacheAsync(int providerId)
        {
            _cache.Remove($"ProviderWithServices_{providerId}");
        }

        public async Task<List<Review>> GetReviewsByServiceIdAsync(int serviceId)
        {
            return await _context.reviews.
                Where(r => r.ServiceId == serviceId).ToListAsync();
        }

        public async Task<List<Brand>> GetBrandsByIdsAsync(IEnumerable<int> brandIds)
        {
            return await _context.Brands
                .Where(b => brandIds.Contains(b.Id))
                .ToListAsync();
        }

        

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }

        
    }
}
