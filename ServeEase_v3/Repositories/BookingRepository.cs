using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using ServeEase_v3.Repositories.Interfaces;
namespace ServeEase_v3.Repositories
{
    public class BookingRepository: CommonRepository<Booking>,IBookingRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly IMemoryCache _cache;
        private static List<Booking> UserBookings = null;

        public BookingRepository(ApplicationDbContext context,IMemoryCache cache):base(context,cache)
        {
            _context = context;
            _cache = cache;
        }
        public async Task<List<Booking>> GetUserBookingsAsync(string userId)
        {
            UserBookings = await _context.Bookings
                .Include(b => b.Service)
                .Where(b => b.UserId == userId)
                .ToListAsync();

            return UserBookings;
        }

        public async Task UpdateBookingsAsync(List<Booking> bookings)
        {
            if (bookings == null || !bookings.Any())
            {
                return;
            }
            _cache.Remove($"BookingCache_{bookings[0].Service.ProviderId}");
            _context.Bookings.UpdateRange(bookings);
            await _context.SaveChangesAsync();
        }

        public async Task<Booking> GetBookingByIdAsync(int bookingId)
        {

            List<Booking> bookings = UserBookings;

            if (bookings != null)
            {

                Booking bookingFromUserBookings = bookings
                    .Where(b => b != null && b.Id == bookingId)
                    .FirstOrDefault();

                if (bookingFromUserBookings != null)
                {
                    return bookingFromUserBookings;
                }
            }


            return await _context.Bookings.Include(b => b.Service).FirstOrDefaultAsync(b => b.Id == bookingId);
        }



        public async Task UpdateBookingAsync(Booking booking)
        {
            _cache.Remove($"BookingCache_{booking.Service.ProviderId}");
            _context.Bookings.Update(booking);
            await _context.SaveChangesAsync();
        }
        public async Task<List<DateTime>> GetAvailableDatesAsync(int providerId)
        {

            return await _context.Availabilities
                .Where(a => a.ProviderId == providerId)
                .Where(a => _context.Bookings.Count(b => b.BookingDate == a.AvailableDate && b.Status == BookingStatus.confirmed) < a.MaxBookings)
                .Select(a => a.AvailableDate)
                .ToListAsync();
        }


        public async Task<bool> IsServiceAvailableAsync(int providerId, DateTime date)
        {
            var availability = await _context.Availabilities
                .FirstOrDefaultAsync(a => a.ProviderId == providerId && a.AvailableDate == date);

            if (availability == null)
                return false;

            var bookingsOnDate = await _context.Bookings
                .CountAsync(b => b.Service.ProviderId == providerId && b.BookingDate == date && b.Status == BookingStatus.confirmed);

            return bookingsOnDate < availability.MaxBookings;
        }
        public async Task<List<Slot>> GetAvailableSlotsAsync(int serviceId, DateTime ServiceDate)
        {
            Service service = await _context.Services.Where(s => s.Id == serviceId).FirstOrDefaultAsync();
            Provider provider = await _context.Providers.Where(p => p.Id == service.ProviderId).FirstOrDefaultAsync();
            Availability availability = await _context.Availabilities.Where(a => a.AvailableDate == ServiceDate && a.ProviderId == provider.Id).FirstOrDefaultAsync();
            List<Slot> existedslots = await GetSlotByAvailability(availability.Id);

            if (existedslots.Any())
            {
                return existedslots;
            }
            else
            {
                return new List<Slot>();
            }
        }
        public async Task AddBookingAsync(Booking booking)
        {
            await _context.Bookings.AddAsync(booking);
            await _context.SaveChangesAsync();
        }






        //provider 

        public bool HasConfirmedBookings(Service service)
        {
            return service.Bookings.Any(b => b.Status == BookingStatus.confirmed);
        }
        public List<ProviderBookingsViewModel> GetTodayBookings(int providerId)
        {

            var today = DateTime.Today.AddDays(1);
            var bookings = (from b in GetBookings(providerId)
                            join s in _context.ServiceSlots on b.SlotId equals s.Id
                            where b.Service.ProviderId == providerId
                                  && b.BookingDate.Date == today
                                  && b.Status == BookingStatus.confirmed
                            orderby s.StartTime
                            select new ProviderBookingsViewModel
                            {
                                BookingId = b.Id,
                                ServiceName = b.Service.ServiceName,
                                CustomerName = b.user.UserName,
                                CustomerContact = b.user.PhoneNumber,
                                BookingDate = b.BookingDate,
                                CustomerEmail = b.user.Email,
                                CustomerPhone = b.user.PhoneNumber,
                                CustomerAddress = b.BookingAddress,
                                ProviderId = b.Service.ProviderId,
                                IsServiceStarted = b.IsServiceStarted,
                                StartTime = s.StartTime,
                                EndTime = s.EndTime
                            }).ToList();


            return bookings;
        }

        public List<Booking> GetBookings(int ProviderID)
        {
            if (!_cache.TryGetValue($"BookingCache_{ProviderID}", out List<Booking> bookings))
            {
                bookings = _context.Bookings
                    .Include(b => b.Service)
                    .Include(b => b.user)
                    .Include(b => b.BookingAddress)
                    .Where(b => b.Service.ProviderId == ProviderID)
                    .ToList();


                var cacheOptions = new MemoryCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30),
                    SlidingExpiration = TimeSpan.FromMinutes(10)
                };

                _cache.Set($"BookingCache_{ProviderID}", bookings, cacheOptions);
            }

            return bookings;
        }
        public List<ProviderBookingsViewModel> GetBookingHistory(int providerId)
        {

            var today = DateTime.Today;
            var bookings = GetBookings(providerId)
                .Where(b => b.Service.ProviderId == providerId && b.BookingDate.Date < today)
                .Select(b => new ProviderBookingsViewModel
                {
                    BookingId = b.Id,
                    ServiceName = b.Service.ServiceName,
                    CustomerName = b.user.UserName,
                    CustomerContact = b.user.PhoneNumber,
                    BookingDate = b.BookingDate
                }).ToList();

            return bookings;
        }


        public async Task<List<Slot>> GetSlotsByProviderIdAsync(int providerId, DateTime date)
        {
            // Fetch slots for the specific provider and date
            return await _context.ServiceSlots.
                Include(s => s.Availability)
                .Where(s => s.Availability.ProviderId == providerId && s.StartTime == date.TimeOfDay)
                .ToListAsync();
        }

        public async Task AddSlotsAsync(List<Slot> slots)
        {
            await _context.ServiceSlots.AddRangeAsync(slots);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateSlotsAsync(List<Slot> slot)
        {
            _context.ServiceSlots.UpdateRange(slot);
            await _context.SaveChangesAsync();
        }
        public async Task UpdateSlotAsync(Slot slot)
        {
            _context.ServiceSlots.Update(slot);
            await _context.SaveChangesAsync();
        }

        public async Task<Slot> GetSlotByIdAsync(int slotId)
        {
            return await _context.ServiceSlots.FirstOrDefaultAsync(s => s.Id == slotId);
        }
        public async Task<List<Slot>> GetSlotByAvailabilityId(int availabilityId)
        {
            List<Slot> slots = await GetSlotByAvailability(availabilityId);
            if (slots == null)
            {
                return null;
            }

            return slots;
        }
    }
}
