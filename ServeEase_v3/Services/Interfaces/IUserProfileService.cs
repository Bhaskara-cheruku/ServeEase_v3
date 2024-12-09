namespace ServeEase_v3.Services.Interfaces
{
    public interface IUserProfileService
    {
        public interface IUserProfileService
        {
            Task<User> GetUserAsync(ClaimsPrincipal principal);
            Task<User> GetUserByIdAsync(string userId);
            Task<IdentityResult> UpdateUserAsync(User user, User updatedUser);
            Task<Service> GetServiceWithProviderAsync(int id);
            Task<UserAddress> GetAddressAsync(int AddressId);
        }
    }
}
