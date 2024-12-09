namespace ServeEase_v3.Services
{
    public class CartService : ICartService
    {
        private readonly ICartRepository _cartRepository;
        private readonly IBookingService _bookingService;
      
        public CartService(ICartRepository cartRepository, IBookingService bookingService)
        {
            _cartRepository = cartRepository;
            _bookingService = bookingService;

        }

        public async Task<bool> AddToCartAsync(int serviceId, int quantity, DateTime bookingDate, string userId, int SlotId)
        {
            if (string.IsNullOrEmpty(userId))
                return false; // User not logged in

            var service = await _cartRepository.GetServiceAsync(serviceId);
            if (service == null)
                return false; // Service not found

            var isAvailable = await _bookingService.IsServiceAvailableAsync(service.ProviderId, bookingDate);
            if (!isAvailable)
                return false; // Service not available on the selected date

            
                var newCartItem = new Cart
                {
                    ServiceId = serviceId,
                    UserId = userId,
                    Quantity = quantity,
                    AddedDate = DateTime.UtcNow,
                    ServiceDate = bookingDate,
                    SlotId=SlotId
                };

                await _cartRepository.AddCartItemAsync(newCartItem);
            

            return true; // Successfully added to cart
        }

        public async Task<List<CartItemViewModel>> GetCartItemsAsync(string userId)
        {
            return await _cartRepository.GetCartItemsAsync(userId);
        }

        public async Task RemoveFromCartAsync(string userId, int serviceId)
        {
             await _cartRepository.RemoveFromCartAsync(userId, serviceId);
        }

        public async Task ClearCartAsync(string userId)
        {
            await _cartRepository.ClearCartAsync(userId);
        }
        //public async Task<List<CartItemViewModel>> GetCartItemsForCheckoutAsync(string userId)
        //{
        //    var cartItems = await _cartRepository.GetCartItemsByUserIdAsync(userId);

        //    // Map Cart to CartItemViewModel
        //    return cartItems.Select(c => new CartItemViewModel
        //    {
        //        ServiceId = c.ServiceId,
        //        CartId = c.Id,
        //        ServiceName = c.service.ServiceName,
        //        Price = c.service.Price,
        //        Quantity = c.Quantity,
        //        ServiceDate = c.ServiceDate
        //    }).ToList();
        //}

        public async Task<bool> ProcessPaymentAsync(string userId)
        {
            if (string.IsNullOrEmpty(userId))
            {
                return false; // User is not logged in
            }

            var cartItems = await _cartRepository.GetCartItemsByUserIdAsync(userId);

            if (cartItems == null || !cartItems.Any())
            {
                return false; // No items in the cart
            }

            foreach (var cartItem in cartItems)
            {
                var booking = new Booking
                {
                    ServiceId = cartItem.ServiceId,
                    Service = cartItem.service,
                    UserId = userId,
                    BookingDate = cartItem.ServiceDate,
                    Status = BookingStatus.confirmed,
                    CancellationReason = "Null",
                    SlotId = cartItem.SlotId  
                };

                await _cartRepository.AddBookingAsync(booking);
            }

            await ClearCartAsync(userId);

            return true;
        }

    }

}

