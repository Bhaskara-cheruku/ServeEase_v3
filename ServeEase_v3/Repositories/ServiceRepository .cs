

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

        public async Task<List<Service>> GetServicesAsync(string category, string query)
        {
            var services = _context.Services.Include(s=> s.Provider).Where(s => s.Provider.IsApproved).AsQueryable();

            if (!string.IsNullOrEmpty(category))
            {
                services = services.Where(s => s.ServiceName.Contains(category) || s.Description.Contains(category) || s.Category == category && s.Provider.IsApproved);
            }
            if (!string.IsNullOrEmpty(query))
            {
                services = services.Where(s => s.ServiceName.Contains(query) || s.Description.Contains(query) || s.Category == category && s.Provider.IsApproved);
            }

            return await services.ToListAsync();
        }

        public async Task<Service> GetServiceWithProviderAsync(int id)
        {
            return await _context.Services
                .Include(s => s.Provider)
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        //public async Task<List<DateTime>> GetAvailableDatesAsync(int providerId)
        //{

        //    return await _context.Availabilities
        //        .Where(a => a.ProviderId == providerId)
        //        .Where(a => _context.Bookings.Count(b => b.BookingDate == a.AvailableDate && b.Status == BookingStatus.confirmed) < a.MaxBookings)
        //        .Select(a => a.AvailableDate)
        //        .ToListAsync();
        //}
        

        //public async Task<bool> IsServiceAvailableAsync(int providerId, DateTime date)
        //{
        //    var availability = await _context.Availabilities
        //        .FirstOrDefaultAsync(a => a.ProviderId == providerId && a.AvailableDate == date);

        //    if (availability == null)
        //        return false;

        //    var bookingsOnDate = await _context.Bookings
        //        .CountAsync(b => b.Service.ProviderId == providerId && b.BookingDate == date   && b.Status == BookingStatus.confirmed);

        //    return bookingsOnDate < availability.MaxBookings;
        //}

        public async Task<IEnumerable<Service>> GetAllServicesAsync()
        {
            return await _context.Services.Include(s => s.Provider).ToListAsync();
        }

        private static List<Booking> UserBookings = null;
        //public async Task<List<Booking>> GetUserBookingsAsync(string userId)
        //{
        //    UserBookings = await _context.Bookings
        //        .Include(b => b.Service)
        //        .Where(b => b.UserId == userId)
        //        .ToListAsync();

        //    return UserBookings;
        //}

        //public async Task UpdateBookingsAsync(List<Booking> bookings)
        //{
        //    if (bookings == null || !bookings.Any())
        //    {
        //        return;
        //    }
        //    _cache.Remove($"BookingCache_{bookings[0].Service.ProviderId}");
        //    _context.Bookings.UpdateRange(bookings);
        //    await _context.SaveChangesAsync();
        //}

        

        //public async Task<Booking> GetBookingByIdAsync(int bookingId)
        //{
            
        //    List<Booking> bookings = UserBookings;

        //    if (bookings != null)
        //    {
                
        //        Booking bookingFromUserBookings = bookings
        //            .Where(b => b != null && b.Id == bookingId)
        //            .FirstOrDefault();

        //        if (bookingFromUserBookings != null)
        //        {
        //            return bookingFromUserBookings;
        //        }
        //    }

           
        //    return await _context.Bookings.Include(b=>b.Service).FirstOrDefaultAsync(b => b.Id == bookingId);
        //}



        //public async Task UpdateBookingAsync(Booking booking)
        //{
        //    _cache.Remove($"BookingCache_{booking.Service.ProviderId}");
        //    _context.Bookings.Update(booking);
        //    await _context.SaveChangesAsync();
        //}
        //public void AddReview(Review review)
        //{
        //    var existingReview = _context.reviews.FirstOrDefault(r => r.BookingId == review.BookingId);
        //    if (existingReview != null)
        //    {
        //        throw new Exception("You have already submitted a review for this booking.");
        //    }

        //    _context.reviews.Add(review);
        //    _context.SaveChanges();
        //}


//        public async Task<User> GetUserAsync(String UserId)
//        {
//            return await _context.Users.Include(u => u.Addresses).FirstOrDefaultAsync(u => u.Id == UserId);
//}
        

        //public async Task<List<Slot>> GetAvailableSlotsAsync(int serviceId,DateTime ServiceDate)
        //{
        //    Service service = await _context.Services.Where(s => s.Id == serviceId).FirstOrDefaultAsync();
        //    Provider provider = await _context.Providers.Where(p => p.Id == service.ProviderId).FirstOrDefaultAsync();
        //    Availability availability = await _context.Availabilities.Where(a => a.AvailableDate == ServiceDate && a.ProviderId==provider.Id).FirstOrDefaultAsync();
        //    List<Slot> existedslots = await _providerRepository.GetSlotByAvailability(availability.Id);

        //    if (existedslots.Any())
        //    {
        //        return existedslots;
        //    }
        //    else
        //    {
        //        return new List<Slot>();
        //    }
        //}
        //public async Task UpdateUserAsync(User user)
        //{
        //    var result = await _userManager.UpdateAsync(user);
            
        //}
        
        //public async Task AddUserAddressAsync(UserAddress address)
        //{
        //    _context.UserAddresses.Add(address);
        //    await _context.SaveChangesAsync();
        //}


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

        //public async Task<bool> AddAddressAsync(UserAddress address)
        //{
        //    await _context.UserAddresses.AddAsync(address);
        //    return true;
        //}

        //public async Task<UserAddress> GetAddressAsync(string userId, int id)
        //{
        //    return await _context.UserAddresses
        //        .FirstOrDefaultAsync(a => a.Id == id && a.UserId == userId);
        //}

        //public async Task<List<UserAddress>> GetUserAddressesAsync(string userId)
        //{
        //    return await _context.UserAddresses
        //        .Where(a => a.UserId == userId).ToListAsync();
        //}

        //public async Task<bool> DeleteAddressAsync(UserAddress address)
        //{
        //    _context.UserAddresses.Remove(address);
        //    return true;
        //}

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







        //Provider Related Services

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
    }
}
