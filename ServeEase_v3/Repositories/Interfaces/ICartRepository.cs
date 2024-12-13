namespace ServeEase_v3.Repositories.Interfaces
{
    public interface ICartRepository
    {
        Task<Cart> GetCartItemAsync(int serviceId, string userId);
        Task AddCartItemAsync(Cart cartItem);
        Task UpdateCartItemAsync(Cart cartItem);
        Task<List<CartItemViewModel>> GetCartItemsAsync(string userId);
        Task RemoveFromCartAsync(string userId, int serviceId);
        Task ClearCartAsync(string userId);
        Task<List<Cart>> GetCartItemsByUserIdAsync(string userId);

        //Task<Service> GetServiceAsync(int serviceId);
        //Task AddBookingAsync(Booking booking);
        //Task<List<UserAddress>> GetUserAddressAsync(string UserId);
    }
}
