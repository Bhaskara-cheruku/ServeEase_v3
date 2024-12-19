namespace ServeEase_v3.Services
{
    public class CartService : ICartService
    {
        private readonly ICartRepository _cartRepository;
        private readonly IBookingService _bookingService;
        private readonly UserProfileService _profileService;
        private readonly IServiceRepository _serviceRepository;
        private readonly IBookingRepository _bookingRepository;
        private readonly IUserRepository _userRepository;
        public CartService(ICartRepository cartRepository, IBookingService bookingService, UserProfileService userProfileService, IServiceRepository serviceRepository, IBookingRepository bookingRepository, IUserRepository userRepository)
        {
            _cartRepository = cartRepository;
            _bookingService = bookingService;
            _profileService = userProfileService;
            _serviceRepository = serviceRepository;
            _bookingRepository = bookingRepository;
            _userRepository = userRepository;
        }

        public async Task<bool> AddToCartAsync(int serviceId, int quantity, DateTime bookingDate, string userId, int SlotId)
        {

            if (string.IsNullOrEmpty(userId))
                return false;
            

            Service service = await _serviceRepository.GetServiceAsync(serviceId);
            if (service == null)
                return false; 

            bool isAvailable = await _bookingService.IsServiceAvailableAsync(service.ProviderId, bookingDate);
            if (!isAvailable)
                return false; 

                var newCartItem = new Cart
                {
                    ServiceId = serviceId,
                    UserId = userId,
                    //Quantity = quantity,
                    AddedDate = DateTime.UtcNow,
                    ServiceDate = bookingDate,
                    SlotId=SlotId
                };

                await _cartRepository.AddCartItemAsync(newCartItem);
            

            return true; 
        }
        public async Task<List<CartItemViewModel>> GetCartItemsAsync(string userId)
        {
            return await _cartRepository.GetCartItemsAsync(userId);
        }
        public async Task<List<UserAddress>> GetAddressAsync(string userId)
        {
            return await _userRepository.GetUserAddressAsync(userId);
        }

        public async Task RemoveFromCartAsync(string userId, int serviceId)
        {
             await _cartRepository.RemoveFromCartAsync(userId, serviceId);
        }

        public async Task ClearCartAsync(string userId)
        {
            await _cartRepository.ClearCartAsync(userId);
        }
        

        public async Task<bool> ProcessPaymentAsync(string userId, int AddressId)
        {
            if (string.IsNullOrEmpty(userId))
            {
                return false; 
            }

            var cartItems = await _cartRepository.GetCartItemsByUserIdAsync(userId);

            if (cartItems == null || !cartItems.Any())
            {
                return false; 
            }
            UserAddress selectedAddress = await _profileService.GetAddressAsync(userId,AddressId);
            foreach (var cartItem in cartItems)
            {
                Booking booking = new Booking
                {
                    ServiceId = cartItem.ServiceId,
                    Service = cartItem.service,
                    UserId = userId,
                    BookingDate = cartItem.ServiceDate,
                    Status = BookingStatus.confirmed,
                    CancellationReason = "Null",
                    SlotId = cartItem.SlotId ,
                    BookingAddress = selectedAddress,
                    AddressLine1Snapshot=selectedAddress.AddressLine1,
                    AddressLine2Snapshot=selectedAddress.AddressLine2,
                    CitySnapshot = selectedAddress.City,
                    PostalCodeSnapshot=selectedAddress.PostalCode,
                    LatitudeSnapshot=selectedAddress.Latitude,
                    StateSnapshot = selectedAddress.State,
                    LongitudeSnapshot=selectedAddress.Longitude,
                    
                };

                await _bookingRepository.AddBookingAsync(booking);
            }

            await ClearCartAsync(userId);

            return true;
        }

    }

}

