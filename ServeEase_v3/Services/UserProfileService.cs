
using Microsoft.Extensions.Caching.Memory;

namespace ServeEase_v3.Services
{
    public class UserProfileService : IUserProfileService
    {
        private readonly UserManager<User> _userManager;
        private readonly IMemoryCache _cache;

        public UserProfileService(UserManager<User> userManager,IMemoryCache cache)
        {
            _userManager = userManager;
            _cache = cache;
        }

        public async Task<User> GetUserAsync(ClaimsPrincipal principal)
        {
            return await _userManager.GetUserAsync(principal);
        }

        public async Task<User> GetUserByIdAsync(string userId)
        {
            if (!_cache.TryGetValue($"User_{userId}", out User cachedUser))
            {
               
                cachedUser = await _userManager.FindByIdAsync(userId);

                if (cachedUser != null)
                {
                    
                    _cache.Set($"User_{userId}", cachedUser, TimeSpan.FromMinutes(30));
                }
            }

            return cachedUser;
        }

        public async Task<IdentityResult> UpdateUserAsync(User user, User updatedUser)
        {
            user.UserName = updatedUser.UserName;
            user.Email = updatedUser.Email;
            user.Street = updatedUser.Street;
            user.City = updatedUser.City;
            user.State = updatedUser.State;
            user.PostalCode = updatedUser.PostalCode;
            user.Country = updatedUser.Country;
            user.Gender = updatedUser.Gender;
            user.Language = updatedUser.Language;
            user.PhoneNumber = updatedUser.PhoneNumber;

            if (updatedUser.Photo != null)
            {
                user.Photo = updatedUser.Photo;
            }

            return await _userManager.UpdateAsync(user);
        }

        //public async Task<bool> IsServiceAvailable(int providerId, DateTime date)
        //{
        //    var availability = await _context.ProviderAvailabilities
        //        .FirstOrDefaultAsync(a => a.ProviderId == providerId && a.AvailableDate == date);

        //    if (availability == null)
        //        return false;

        //    var bookingsOnDate = await _context.Bookings
        //        .CountAsync(b => b.ProviderId == providerId && b.BookingDate == date);

        //    return bookingsOnDate < availability.MaxBookings;
        //}
        //[HttpPost]
        //public async Task<IActionResult> BookService(int serviceId, DateTime bookingDate)
        //{
        //    var service = await _context.Services.Include(s => s.Provider).FirstOrDefaultAsync(s => s.Id == serviceId);
        //    if (service == null)
        //        return NotFound();

        //    var isAvailable = await IsServiceAvailable(service.ProviderId, bookingDate);
        //    if (!isAvailable)
        //    {
        //        ModelState.AddModelError("", "The service is not available on the selected date.");
        //        return View(); // Redirect to booking form or handle error
        //    }

        //    var booking = new Booking
        //    {
        //        ServiceId = serviceId,
        //        BookingDate = bookingDate,
        //        UserId = User.Identity.Name, // Assuming you have authentication
        //        ProviderId = service.ProviderId,
        //        Status = "Pending"
        //    };

        //    _context.Bookings.Add(booking);
        //    await _context.SaveChangesAsync();

        //    return RedirectToAction("MyBookings"); // Redirect to the user's bookings page
        //}
        //public async Task<IActionResult> MyBookings()
        //{
        //    var userId = User.Identity.Name; // Assuming authentication
        //    var bookings = await _context.Bookings
        //        .Include(b => b.Service)
        //        .Where(b => b.UserId == userId)
        //        .ToListAsync();

        //    return View(bookings);
        //}


    }
}
