namespace ServeEase_v3.Services.Interfaces
{
    public interface IUserProfileService
    {
        public interface IUserProfileService
        {
            Task<User> GetUserAsync(ClaimsPrincipal principal);
            Task<User> GetUserByIdAsync(string userId);
            Task<IdentityResult> UpdateUserAsync(User user, User updatedUser);
            
            Task<UserAddress> GetAddressAsync(int AddressId);

            Task<bool> AddUserAddressAsync(UserAddress address, string UserId);
        }
    }
}
