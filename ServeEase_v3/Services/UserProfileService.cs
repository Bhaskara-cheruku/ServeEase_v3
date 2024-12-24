

using Microsoft.Extensions.Caching.Memory;

namespace ServeEase_v3.Services
{
    public class UserProfileService : IUserProfileService
    {
        private readonly UserManager<User> _userManager;
        private readonly IMemoryCache _cache;
        private readonly IServiceRepository _serviceRepository;
        private readonly ApplicationDbContext _context;
        private readonly IUserRepository _userRepository;
        public UserProfileService(UserManager<User> userManager,IMemoryCache cache,IServiceRepository serviceRepository,ApplicationDbContext context,IUserRepository userRepository)
        {
            _userManager = userManager;
            _cache = cache;
            _serviceRepository=serviceRepository;
            _context = context;
            _userRepository = userRepository;
        }

        public async Task<User> GetUserAsync(ClaimsPrincipal principal)
        {

            User user = await _userManager.GetUserAsync(principal);
            return await GetUserByIdAsync(user.Id);
        }

        public async Task<User> GetUserByIdAsync(string userId)
        {
            if (!_cache.TryGetValue($"User_{userId}", out User cachedUser))
            {

                cachedUser = await _userRepository.GetUserAsync(userId);

                if (cachedUser != null)
                {

                    _cache.Set($"User_{userId}", cachedUser, TimeSpan.FromMinutes(30));
                }
            }

            return cachedUser;
        }

        public async Task<bool> UpdateUserAsync(User user, User updatedUser)
        {
            
            var currentUser = await _userRepository.GetUserAsync(user.Id);

            if (currentUser == null)
            {
                return false; 
            }
            if (currentUser.Email != updatedUser.Email) 
            {
                currentUser.EmailConfirmed = false;
            }
           
            currentUser.UserName = updatedUser.UserName;
            currentUser.Email = updatedUser.Email;
            currentUser.Street = updatedUser.Street;
            currentUser.City = updatedUser.City;
            currentUser.State = updatedUser.State;
            currentUser.PostalCode = updatedUser.PostalCode;
            currentUser.Country = updatedUser.Country;
            currentUser.Gender = updatedUser.Gender;
            currentUser.Language = updatedUser.Language;
            currentUser.PhoneNumber = updatedUser.PhoneNumber;
            currentUser.NormalizedEmail = updatedUser.Email.ToUpper();
            if (updatedUser.Photo != null)
            {
                currentUser.Photo = updatedUser.Photo;
            }

            
            var result = await _userManager.UpdateAsync(currentUser);

            if (result.Succeeded)
            {
                _cache.Remove($"User_{user.Id}");
                return true;
            }
            else
            {
                
                return false;
            }
        }


        public async Task<UserAddress> GetAddressAsync(string UserId,int AddressId)
        {
            User user = await _userRepository.GetUserAsync(UserId);
            UserAddress address = user.Addresses.FirstOrDefault(a => a.Id == AddressId);
            return address;
        }
        
        public async Task<bool> AddUserAddressAsync(UserAddress address, string userId)
        {
            User user = await GetUserByIdAsync(userId);

            if (user == null)
            {
                return false;
            }

            address.UserId = user.Id;

            await _userRepository.AddUserAddressAsync(address);

            _cache.Remove($"User_{user.Id}");

            return true;
        }


        public async Task<bool> UpdateAddressAsync(UserAddress address, string userId)
        {
            var existingAddress = await _userRepository.GetAddressAsync(userId, address.Id);
            if (existingAddress == null)
            {
                return false;
            }

            existingAddress.AddressLine1 = address.AddressLine1;
            existingAddress.AddressLine2 = address.AddressLine2;
            existingAddress.City = address.City;
            existingAddress.State = address.State;
            existingAddress.PostalCode = address.PostalCode;
            existingAddress.IsPrimary = address.IsPrimary;

            await _serviceRepository.SaveChangesAsync();
            _cache.Remove($"User_{userId}");
            return true;
        }

        public async Task<bool> DeleteAddressAsync(string userId, int id)
        {
            var address = await _userRepository.GetAddressAsync(userId, id);
            if (address == null)
            {
                return false;
            }
            await _userRepository.DeleteAddressAsync(address);
            await _serviceRepository.SaveChangesAsync();
            _cache.Remove($"User_{userId}");
            return true;
        }



        public async Task<List<Service>> GetRecommendedServicesAsync(string userId)
        {
            var userBookings = await _context.Bookings
                .Where(b => b.UserId == userId)
                .Select(b => b.ServiceId)
                .Distinct()
                .ToListAsync();

            var recentCategories = await _context.Services
                .Where(s => userBookings.Contains(s.Id))
                .Select(s => s.Category)
                .Distinct()
                .ToListAsync();

            var recommendedServices = await _context.Services
                .Where(s => recentCategories.Contains(s.Category) && !userBookings.Contains(s.Id))
                .Take(5)
                .ToListAsync();

            return recommendedServices;
        }

        private double CalculateSimilarity(string desc1, string desc2)
        {
            var words1 = desc1.ToLower().Split(' ').Distinct();
            var words2 = desc2.ToLower().Split(' ').Distinct();

            var commonWords = words1.Intersect(words2).Count();
            var totalWords = words1.Union(words2).Count();

            return (double)commonWords / totalWords;
        }

        public async Task<List<Service>> GetRecommendedServicesByDescriptionAsync(string userId)
        {
            // Get the list of services the user has booked
            var userBookings = await _context.Bookings
                .Where(b => b.UserId == userId)
                .Select(b => b.ServiceId)
                .Distinct()
                .ToListAsync();

            // Get the descriptions of those services
            var recentServices = await _context.Services
                .Where(s => userBookings.Contains(s.Id))
                .ToListAsync();

            var allServices = await _context.Services.ToListAsync();
            var recommendedServices = new List<Service>();

            foreach (var recentService in recentServices)
            {
                foreach (var service in allServices)
                {
                    if (service.Id != recentService.Id)
                    {
                        var similarity = CalculateSimilarity(recentService.Description, service.Description);
                        if (similarity > 0.5) // Adjust similarity threshold
                        {
                            recommendedServices.Add(service);
                        }
                    }
                }
            }

            return recommendedServices.Distinct().Take(5).ToList();
        }



        public async Task<List<Service>> GetProviderBasedRecommendationsAsync(string userId)
        {
            // Get the providers of the services the user has booked
            var providerIds = await _context.Bookings
                .Where(b => b.UserId == userId)
                .Select(b => b.Service.ProviderId)
                .Distinct()
                .ToListAsync();

            // Recommend other services by the same providers
            var recommendedServices = await _context.Services
                .Where(s => providerIds.Contains(s.ProviderId))
                .Take(5) // Limit recommendations
                .ToListAsync();

            return recommendedServices;
        }
        public async Task<List<Service>> GetPopularServicesAsync()
        {
            return await _serviceRepository.GetPopularServicesAsync();
        }



    }
}
