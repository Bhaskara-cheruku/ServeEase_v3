using ServeEase_v3.Models;

namespace ServeEase_v3.Repositories.Interfaces
{
    public interface ICartRepository
    {
        Task<Cart> GetCartItemAsync(int serviceId, string userId);
        Task AddCartItemAsync(Cart cartItem);
        Task UpdateCartItemAsync(Cart cartItem);
        Task<Service> GetServiceAsync(int serviceId);
    }
}
