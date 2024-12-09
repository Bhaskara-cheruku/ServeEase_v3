namespace ServeEase_v3.Services.Interfaces
{
    public interface ICartService
    {
        Task<bool> AddToCartAsync(int serviceId, int quantity, DateTime bookingDate, string userId,int SlotId);
        Task<List<CartItemViewModel>> GetCartItemsAsync(string userId);
        Task<List<UserAddress>> GetAddressAsync(string userId);
        Task RemoveFromCartAsync(string userId, int serviceId);
        Task ClearCartAsync(string userId);
        //Task<List<CartItemViewModel>> GetCartItemsForCheckoutAsync(string userId);
        Task<bool> ProcessPaymentAsync(string userId,int AddressId);
    }
}

