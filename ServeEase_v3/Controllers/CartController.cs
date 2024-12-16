using Microsoft.AspNetCore.Mvc;

namespace ServeEase_v3.Controllers
{
    public class CartController : BaseController
    {

        private readonly ICartService _cartService;
        private readonly IBookingService _bookingService;

        public CartController(ICartService cartService, CategoryService categoryService, IBookingService bookingService,UserProfileService userProfileService)
            : base(categoryService, userProfileService)
        {
            _cartService = cartService;
            _bookingService = bookingService;
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> AddToCart(int serviceId, int quantity, DateTime bookingDate, int slotId)
        {

            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            var success = await _cartService.AddToCartAsync(serviceId, quantity, bookingDate, userId, slotId);

            if (!success)
            {
                TempData["ErrorMessage"] = "Unable to add the service to the cart. Please check availability or try again.";
                return RedirectToAction("SearchServices", new { serviceId });
            }

            return RedirectToAction("Cart");
        }

        [HttpPost]
        public async Task<IActionResult> RemoveFromCart(int serviceId)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            await _cartService.RemoveFromCartAsync(userId, serviceId);
            return RedirectToAction("Cart");
        }

        public async Task<IActionResult> Cart()
        {
            string userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            List<CartItemViewModel> cartItems = await _cartService.GetCartItemsAsync(userId);
            List<UserAddress> address = await _cartService.GetAddressAsync(userId);
            List<Slot> selectedSlot = await _bookingService.GetSlotsbyIdAsync(cartItems);

            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }
            CartViewModel model = new CartViewModel
            {
                CartItems = cartItems,
                Addresses = address,
                slots=selectedSlot

            };
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Checkout(int AddressId)
        {

            string userId = GetLoggedInUserId();
            User user = await GetLoginUser(userId);
            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            List<CartItemViewModel> cartItems = await _cartService.GetCartItemsAsync(userId);
            UserAddress existingAddress = user.Addresses.FirstOrDefault(a => a.Id == AddressId);
            List<Slot> selectedSlot = await _bookingService.GetSlotsbyIdAsync(cartItems);

            PaymentViewModel model = new PaymentViewModel
            {
                cartItems = cartItems,
                AddressId = AddressId,
                User = user,
                Address = existingAddress,
                slots = selectedSlot,
                

            };

            if (cartItems == null || !cartItems.Any())
            {
                return RedirectToAction("Cart");
            }
            return View(model);
        }
    }
}
