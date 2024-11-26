namespace ServeEase_v3.Services.Interfaces
{
    public interface ICartService
    {
        Task<bool> AddToCartAsync(int serviceId, int quantity, DateTime bookingDate, string userId);
    }
}
