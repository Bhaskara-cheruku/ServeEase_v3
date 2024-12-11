
using System.Net;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using ServeEase_v3.Models;

namespace ServeEase_v3.Services
{
    public class UserProfileService : IUserProfileService
    {
        private readonly UserManager<User> _userManager;
        private readonly IMemoryCache _cache;
        private readonly IServiceRepository _serviceRepository;
        private readonly ApplicationDbContext _context;
        public UserProfileService(UserManager<User> userManager,IMemoryCache cache,IServiceRepository serviceRepository,ApplicationDbContext context)
        {
            _userManager = userManager;
            _cache = cache;
            _serviceRepository=serviceRepository;
            _context = context;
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
               
                cachedUser = await _serviceRepository.GetUserAsync(userId);

                if (cachedUser != null)
                {
                    
                    _cache.Set($"User_{userId}", cachedUser, TimeSpan.FromMinutes(30));
                }
            }

            return cachedUser;
        }

        public async Task<bool> UpdateUserAsync(User user, User updatedUser)
        {
            // Get the latest user from the database to ensure the ConcurrencyStamp is up-to-date
            var currentUser = await _serviceRepository.GetUserAsync(user.Id);

            if (currentUser == null)
            {
                return false; // Handle case where user no longer exists
            }
            if (currentUser.Email != updatedUser.Email) 
            {
                currentUser.EmailConfirmed = false;
            }
            // Update fields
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

            // Update using UserManager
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
            User user = await _serviceRepository.GetUserAsync(UserId);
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
            await _serviceRepository.AddUserAddressAsync(address);

            _cache.Remove($"User_{user.Id}");

            return true;
        }



    }
}
