using ServeEase_v3.Models;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;
using ServeEase_v3.Services.Interfaces;
namespace ServeEase_v3.Services
{
    public class UserProfileService : IUserProfileService
    {
        private readonly UserManager<User> _userManager;

        public UserProfileService(UserManager<User> userManager)
        {
            _userManager = userManager;
        }

        public async Task<User> GetUserAsync(ClaimsPrincipal principal)
        {
            return await _userManager.GetUserAsync(principal);
        }

        public async Task<User> GetUserByIdAsync(string userId)
        {
            return await _userManager.FindByIdAsync(userId);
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

    }
}
