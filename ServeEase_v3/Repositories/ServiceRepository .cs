

using System.Globalization;
using Microsoft.Extensions.Caching.Memory;
using ServeEase_v3.Models;
using ServeEase_v3.Repositories.Interfaces;

namespace ServeEase_v3.Repositories
{
    public class ServiceRepository: IServiceRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly IMemoryCache _cache;
        private readonly IProviderRepository _providerRepository;
        private readonly UserManager<User> _userManager;
        public ServiceRepository(ApplicationDbContext context,IMemoryCache cache, IProviderRepository providerRepository, UserManager<User> userManager)
        {
            _context = context;
            _cache = cache;
            _providerRepository = providerRepository;
            _userManager = userManager;
        }

        public async Task<List<string>> GetDistinctCategoriesAsync()
        {
            return await _context.Services.Select(s => s.Category).Distinct().ToListAsync();
        }

        

        private double GetDistance(double lat1, double lon1, double lat2, double lon2)
        {
            const double R = 6371; 
            double dLat = ToRadians(lat2 - lat1);
            double dLon = ToRadians(lon2 - lon1);

            double a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                       Math.Cos(ToRadians(lat1)) * Math.Cos(ToRadians(lat2)) *
                       Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
            double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            
            return R * c; 
        }

        private double ToRadians(double angle)
        {
            return angle * Math.PI / 180;
        }


        public async Task<Service> GetServiceWithProviderAsync(int id)
        {
            return await _context.Services
                .Include(s => s.Provider)
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<List<Service>> GetAllServices()
        {
            return await _context.Services.Include(s => s.Provider).ToListAsync();
        }

        private static List<Booking> UserBookings = null;

        public void StoreOtp(int bookingId, string otp)
        {
            _cache.Set(bookingId, otp, TimeSpan.FromMinutes(10));
        }

        public string RetrieveOtp(int bookingId)
        {
            _cache.TryGetValue(bookingId, out string otp);
            return otp;
        }

        public void RemoveOtp(int bookingId)
        {
            _cache.Remove(bookingId);
        }

       

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
        public async Task<Service> GetServiceAsync(int serviceId)
        {
            return await _context.Services
                .Include(s => s.Provider)
                .FirstOrDefaultAsync(s => s.Id == serviceId);
        }

        public async Task AddServiceAsync(Service service)
        {
            _cache.Remove($"ProviderWithServices_{service.ProviderId}");
            _cache.Remove($"Categories");
            _context.Services.Add(service);
            await _context.SaveChangesAsync();
        }

        public async Task<Service> GetServiceByNameAsync(string serviceName)
        {
            return await _context.Services
                .FirstOrDefaultAsync(s => s.ServiceName == serviceName);
        }

        public async Task<Service> GetServiceWithBookingsAsync(int serviceId)
        {
            return await _context.Services
                .Include(s => s.Bookings)
                .Include(s => s.Provider)
                .FirstOrDefaultAsync(s => s.Id == serviceId);
        }
        public async Task RemoveService(Service service)
        {
            _context.Services.Remove(service);
            Console.WriteLine("Service Removed successfully.......");
            _cache.Remove($"ProviderWithServices_{service.ProviderId}");
            var entry = _context.Entry(service);
            Console.WriteLine(entry.State);  

            await _context.SaveChangesAsync();
        }
        public async Task UpdateServiceAsync(Service service)
        {
            _context.Services.Update(service);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Service>> GetPopularServicesAsync()
        {
            return await _context.Services.Include(s => s.Provider)
                .Where(s=>s.IsActive && s.Provider.IsApproved)
                .OrderByDescending(s => s.Bookings.Count) 
                .Take(5)
                .ToListAsync();
        }

    }
}
