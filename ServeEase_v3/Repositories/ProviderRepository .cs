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

        //public async Task AddServiceAsync(Service service)
        //{
        //    _cache.Remove($"ProviderWithServices_{service.ProviderId}");
        //    _cache.Remove($"Categories");
        //    _context.Services.Add(service);
        //    await _context.SaveChangesAsync();
        //}

        //public async Task<Service> GetServiceByNameAsync(string serviceName)
        //{
        //    return await _context.Services
        //        .FirstOrDefaultAsync(s => s.ServiceName == serviceName);
        //}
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



        //public async Task<Service> GetServiceWithBookingsAsync(int serviceId)
        //{
        //    return await _context.Services
        //        .Include(s => s.Bookings)
        //        .Include(s=>s.Provider)
        //        .FirstOrDefaultAsync(s => s.Id == serviceId);
        //}

        //public bool HasConfirmedBookings(Service service)
        //{
        //    return service.Bookings.Any(b => b.Status == BookingStatus.confirmed);
        //}

        //public async Task RemoveService(Service service)
        //{
        //    _context.Services.Remove(service);
        //    _cache.Remove($"ProviderWithServices_{service.ProviderId}");
        //    await _context.SaveChangesAsync();
        //}
        //public async Task UpdateServiceAsync(Service service)
        //{
        //    _context.Services.Update(service);
        //    await _context.SaveChangesAsync();
        //}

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

        //public List<Availability> GetAvailabilitiesByProviderId(int providerId)
        //{
        //    return _context.Availabilities.Where(a => a.ProviderId == providerId).ToList();
        //}

        //public async Task<Availability> GetAvailabilityByIdAsync(int id)
        //{
        //    return await _context.Availabilities.FindAsync(id);
        //}

        //public async Task<Availability> GetAvailabilityAsync(int providerId, DateTime availableDate)
        //{
        //    return await _context.Availabilities
        //        .FirstOrDefaultAsync(a => a.ProviderId == providerId && a.AvailableDate.Date == availableDate.Date);
        //}

        //public async Task AddAvailabilityAsync(Availability availability)
        //{
        //    await _context.Availabilities.AddAsync(availability);
        //    await _context.SaveChangesAsync();
        //}

        //public async Task UpdateAvailabilityAsync(Availability availability)
        //{
        //    _context.Availabilities.Update(availability);
        //    await _context.SaveChangesAsync();
        //}

        //public async Task DeleteAvailabilityAsync(int id)
        //{
        //    var availability = await GetAvailabilityByIdAsync(id);
        //    if (availability != null)
        //    {
        //        _context.Availabilities.Remove(availability);
        //        await _context.SaveChangesAsync();
        //    }
        //}
        //public List<ProviderBookingsViewModel> GetTodayBookings(int providerId)
        //{
            
        //    var today = DateTime.Today;
        //    var bookings = (from b in GetBookings(providerId)
        //                    join s in _context.ServiceSlots on b.SlotId equals s.Id
        //                    where b.Service.ProviderId == providerId
        //                          && b.BookingDate.Date == today
        //                          && b.Status == BookingStatus.confirmed
        //                    orderby s.StartTime
        //                    select new ProviderBookingsViewModel
        //                    {
        //                        BookingId = b.Id,
        //                        ServiceName = b.Service.ServiceName,
        //                        CustomerName = b.user.UserName,
        //                        CustomerContact = b.user.PhoneNumber,
        //                        BookingDate = b.BookingDate,
        //                        CustomerEmail = b.user.Email,
        //                        CustomerPhone = b.user.PhoneNumber,
        //                        CustomerAddress = b.BookingAddress,
        //                        ProviderId = b.Service.ProviderId,
        //                        IsServiceStarted = b.IsServiceStarted,
        //                        StartTime = s.StartTime,
        //                        EndTime = s.EndTime
        //                    }).ToList();


        //    return bookings;
        //}
        
        //public List<Booking> GetBookings(int ProviderID)
        //{
        //    if (!_cache.TryGetValue($"BookingCache_{ProviderID}", out List<Booking> bookings))
        //    {
        //        bookings = _context.Bookings
        //            .Include(b => b.Service)
        //            .Include(b => b.user)
        //            .Include(b=>b.BookingAddress)
        //            .Where(b => b.Service.ProviderId ==  ProviderID)
        //            .ToList();

                
        //        var cacheOptions = new MemoryCacheEntryOptions
        //        {
        //            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30), 
        //            SlidingExpiration = TimeSpan.FromMinutes(10)
        //        };

        //        _cache.Set($"BookingCache_{ProviderID}", bookings, cacheOptions);
        //    }

        //    return bookings;
        //}
        //public List<ProviderBookingsViewModel> GetBookingHistory(int providerId)
        //{
            
        //    var today = DateTime.Today;
        //    var bookings = GetBookings(providerId)
        //        .Where(b => b.Service.ProviderId == providerId && b.BookingDate.Date < today)
        //        .Select(b => new ProviderBookingsViewModel
        //        {
        //            BookingId = b.Id,
        //            ServiceName = b.Service.ServiceName,
        //            CustomerName = b.user.UserName,
        //            CustomerContact = b.user.PhoneNumber,
        //            BookingDate = b.BookingDate
        //        }).ToList();

        //    return bookings;
        //}


        //public async Task<List<Slot>> GetSlotsByProviderIdAsync(int providerId, DateTime date)
        //{
        //    // Fetch slots for the specific provider and date
        //    return await _context.ServiceSlots.
        //        Include(s => s.Availability)
        //        .Where(s => s.Availability.ProviderId == providerId && s.StartTime == date.TimeOfDay)
        //        .ToListAsync();
        //}

        //public async Task AddSlotsAsync(List<Slot> slots)
        //{
        //    await _context.ServiceSlots.AddRangeAsync(slots);
        //    await _context.SaveChangesAsync();
        //}

        //public async Task UpdateSlotsAsync(List<Slot> slot)
        //{
        //    _context.ServiceSlots.UpdateRange(slot);
        //    await _context.SaveChangesAsync();
        //}
        //public async Task UpdateSlotAsync(Slot slot)
        //{
        //    _context.ServiceSlots.Update(slot);
        //    await _context.SaveChangesAsync();
        //}

        //public async Task<Slot> GetSlotByIdAsync(int slotId)
        //{
        //    return await _context.ServiceSlots.FirstOrDefaultAsync(s => s.Id == slotId);
        //}

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }

        //public async Task<List<Slot>> GetSlotByAvailabilityId(int availabilityId)
        //{
        //    List<Slot> slots = await GetSlotByAvailability(availabilityId);
        //    if(slots == null)
        //    {
        //        return null;
        //    }

        //    return slots;
        //}
    }
}
