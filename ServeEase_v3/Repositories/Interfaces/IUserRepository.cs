namespace ServeEase_v3.Repositories.Interfaces
{
    public interface IUserRepository
    {
        Task<List<UserAddress>> GetUserAddressAsync(string UserId);
        void AddReview(Review review);
        Task<User> GetUserAsync(string userId);
        Task UpdateUserAsync(User user);
        Task AddUserAddressAsync(UserAddress address);
        Task<bool> AddAddressAsync(UserAddress address);
        Task<UserAddress> GetAddressAsync(string userId, int id);
        //Task<List<UserAddress>> GetUserAddressesAsync(string userId);
        Task<bool> DeleteAddressAsync(UserAddress address);
    }
}
