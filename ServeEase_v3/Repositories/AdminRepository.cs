using Microsoft.Extensions.Caching.Memory;
using ServeEase_v3.Models;

namespace ServeEase_v3.Repositories
{
    public class AdminRepository : IAdminRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly IMemoryCache _cache;
        public AdminRepository(ApplicationDbContext context, IMemoryCache cache)
        {
            _context = context;
            _cache = cache;
        }

        public async Task<List<User>> GetAllUsers()
        {
            if (!_cache.TryGetValue($"AllUsers", out List<User> cachedUsers))
            {
                List<User> users = await _context.Users.
                    ToListAsync();

                _cache.Set($"AllUsers", users, new MemoryCacheEntryOptions
                {
                    SlidingExpiration = TimeSpan.FromMinutes(10),
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30) // Absolute expiration
                });
            }
            return cachedUsers;
        }

        public async Task<List<Provider>> GetPendingProviders()
        {
            if (!_cache.TryGetValue($"PendingProviders", out List<Provider> cachedProviders))
            {
                List<Provider> PendingProviders = await _context.Providers.Include(p => p.User)
                   .Where(p => !p.IsApproved).ToListAsync();
                _cache.Set($"PendingProviders", PendingProviders, new MemoryCacheEntryOptions
                {
                    SlidingExpiration = TimeSpan.FromMinutes(10),
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30)
                });
            }
            return cachedProviders;
        }
        public async Task ApproveProvider(int providerId)
        {
            List<Provider> providers = await GetPendingProviders();
            _cache.Remove($"PendingProviders");
            foreach (Provider provider in providers)
            {
                if (provider.Id == providerId)
                {
                    provider.IsApproved = true;
                    _context.Providers.Update(provider);
                    await _context.SaveChangesAsync();
                    break;
                } 
            }
            
        }

    }
}
