using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.Extensions.Caching.Memory;
using ServeEase_v3.Models;

namespace ServeEase_v3.Repositories
{
    public class AdminRepository : IAdminRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly IMemoryCache _cache;
        private readonly UserManager<User> _userManager;
        public AdminRepository(ApplicationDbContext context, IMemoryCache cache, UserManager<User> userManager)
        {
            _context = context;
            _cache = cache;
            _userManager = userManager;
        }

        public async Task<AdminDashboardViewModel> GetAllUsers()
        {
            if (!_cache.TryGetValue($"AllUsers", out AdminDashboardViewModel cachedUsers))
            {
                List<User> users = await _userManager.Users.
                    Include(u=> u.Bookings).
                    ThenInclude(b =>b.Service).
                    ThenInclude(s =>s.Provider).
                    ToListAsync();
                List<User> NonAdminUsers = new List<User>();
                foreach (var user in users)
                {
                    if (await _userManager.IsInRoleAsync(user, "User"))
                    {
                        NonAdminUsers.Add(user);
                    }
                }

                List<Provider> providers = await _context.Providers.Include(p => p.User).ToListAsync();
                cachedUsers = new AdminDashboardViewModel
               {
                   Users =NonAdminUsers,
                   Providers = providers
               };

                _cache.Set($"AllUsers", cachedUsers, new MemoryCacheEntryOptions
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
                cachedProviders = await _context.Providers.Include(p => p.User)
                   .Where(p => !p.IsApproved).ToListAsync();
                _cache.Set($"PendingProviders", cachedProviders, new MemoryCacheEntryOptions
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
            _cache.Remove("ApprovedServices");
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
       
        public async Task<List<Service>> GetApprovedServicesAsync()
        {
            if (!_cache.TryGetValue("ApprovedServices", out List<Service> cachedServices))
            {
                cachedServices = await _context.Services
                .Include(s => s.Provider)
                .ThenInclude(p => p.User)
                .Where(s => s.Provider.IsApproved)
                .ToListAsync();

                _cache.Set("ApprovedServices", cachedServices, new MemoryCacheEntryOptions
                {
                    SlidingExpiration = TimeSpan.FromMinutes(10),
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30)
                });
            }
            return cachedServices;
        }

        public async Task<Service> GetServiceByIdAsync(int serviceId)
        {
            return await _context.Services.FindAsync(serviceId);
        }

        public async Task<bool> UpdateServiceAsync(Service service)
        {
            _context.Services.Update(service);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<AdminDashboardViewModel> GetFilteredUsersAndProvidersAsync(string searchTerm)
        {
            // Get cached data
            var cachedData = await GetAllUsers();

            if (cachedData == null)
            {
                return new AdminDashboardViewModel
                {
                    Users = new List<User>(),
                    Providers = new List<Provider>()
                };
            }

            // Filter users
            var filteredUsers = cachedData.Users.AsQueryable();
            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                filteredUsers = filteredUsers.Where(u => u.Id.ToString().Contains(searchTerm) ||
                                                         u.Email.ToLower().Contains(searchTerm) ||
                                                         u.PhoneNumber.Contains(searchTerm));
            }

            // Filter providers
            var filteredProviders = cachedData.Providers.AsQueryable();
            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                filteredProviders = filteredProviders.Where(p => p.Id.ToString().Contains(searchTerm) ||
                                                                 p.BusinessName.ToLower().Contains(searchTerm) ||
                                                                 p.User.Email.ToLower().Contains(searchTerm));
            }

            // Return the filtered results
            return new AdminDashboardViewModel
            {
                Users = filteredUsers.ToList(),
                Providers = filteredProviders.ToList()
            };
        }

        public async Task<User> FindUserByIdAsync(string userId)
        {
            var cachedData = await GetAllUsers();
            _cache.Remove($"AllUsers");
            if (cachedData == null)
            {
                return new User();
            }
            User user = cachedData.Users.FirstOrDefault(u => u.Id == userId);
            return user;
        }

        public async Task<bool> UpdateUserStatus(User user)
        {
            _context.Users.Update(user);
            return await _context.SaveChangesAsync() > 0;
        }
        public async Task<Provider> GetProviderWithUserAsync(int providerId)
        {
            var cachedData = await GetAllUsers();
            _cache.Remove($"AllUsers");
            if (cachedData == null)
            {
                return new Provider();
            }
            Provider provider = cachedData.Providers.FirstOrDefault(p=>p.Id==providerId);
            return provider;
        }

        public async Task<bool> UpdateProviderStatus(Provider provider)
        {
            _context.Providers.Update(provider);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<List<Booking>> UserBookings(string userId)
        {
            var cachedData = await GetAllUsers();
            if (cachedData == null || cachedData.Users == null)
            {
                return new List<Booking>();
            }
            User user = cachedData.Users.FirstOrDefault(u => u.Id == userId);
            if (user == null)
            {
                return new List<Booking>();
            }
            return user.Bookings?.ToList() ?? new List<Booking>();
        }

        public async Task<List<Service>> GetProviderBookings(string userId)
        {
            AdminDashboardViewModel cachedData = await GetAllUsers();

            if (cachedData == null || cachedData.Providers == null)
            {
                return new List<Service>();
            }
            Provider provider = cachedData.Providers.FirstOrDefault(p => p.UserId ==  userId);
            List<Service> services = await _context.Services
                .Include(s => s.Bookings)
                .Include(s=>s.Provider)
                .Where(s => s.ProviderId == provider.Id)
                .ToListAsync();

            return services;

        }


        public async Task<IEnumerable<Booking>> GetRecentBookingsAsync()
        {
            return await _context.Bookings.Include(b => b.Service)
                .OrderByDescending(b => b.BookingDate)
                .Take(10)
                .ToListAsync();
        }

        public async Task<int> GetTotalBookingsAsync()
        {
            return await _context.Bookings.Include(b=>b.Service).CountAsync();
        }

        public async Task<decimal?> GetTotalRevenueAsync()
        {
             decimal PaidAmount = await _context.Bookings
            .Include(b => b.Service)
            .Where(b => b.Service != null)
            .SumAsync(b => b.Service.Price);
            decimal? TotalAmount = await _context.Bookings
            .Include(b => b.Service)
            .Where(b => b.Service != null)
            .SumAsync(b => b.Service.OriginalPrice);
            
            
            return TotalAmount - PaidAmount;
            

        }

        public async Task<int> GetTotalUsersAsync()
        {
            return await _context.Bookings.Select(b => b.UserId).Distinct().CountAsync();
        }

    }
}