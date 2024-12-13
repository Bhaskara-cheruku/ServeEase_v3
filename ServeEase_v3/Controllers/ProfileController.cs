using System.Net;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using Microsoft.Extensions.Caching.Memory;
using ServeEase_v3.Models;

namespace ServeEase_v3.Controllers
{

    public class ProfileController : BaseController
    {
        private readonly UserProfileService _profileService;
        private readonly ApplicationDbContext _context;
        private readonly IBookingService _bookingService;
        private readonly ICartService _cartService;
        private readonly IReviewService _reviewService;
        private readonly IProviderService _providerService;
        private readonly IMemoryCache _cache;
        public ProfileController(IBookingService bookingService, IReviewService reviewService, ICartService cartService, UserProfileService profileService, ApplicationDbContext context, CategoryService categoryService, IProviderService providerService,IMemoryCache cache) : base(categoryService, profileService)
        {
            _profileService = profileService;
            _context = context;
            _bookingService = bookingService;
            _cartService = cartService;
            _reviewService = reviewService;
            _providerService = providerService;
            _cache = cache;
        }
        //public async Task<IActionResult> Index()
        //{
        //    var user = await _profileService.GetUserAsync(User);
        //    if (user == null)
        //    {
        //        return RedirectToAction("Login", "Account");
        //    }

        //    return View(user);
        //}
        //[HttpGet("Profile/GetProfilePicture/{userId}")]
        //public async Task<IActionResult> GetProfilePicture(string userId)
        //{
        //    var user = await _profileService.GetUserAsync(User);
        //    if (user?.Photo != null)
        //    {
        //        return File(user.Photo, "image/jpeg");
        //    }
        //    return NotFound();
        //}
        //[HttpGet]
        //public async Task<IActionResult> Edit()
        //{
        //    var user = await _profileService.GetUserAsync(User);
        //    if (user == null)
        //    {
        //        return NotFound();
        //    }

        //    return PartialView("_EditFormPartial", user);
        //}

        //[HttpPost]
        //public async Task<IActionResult> Edit(User model)
        //{
        //    ModelState.Remove("Addresses");
        //    if (!ModelState.IsValid)
        //    {
        //        return Ok(ModelState);
        //    }

        //    User user = await _profileService.GetUserAsync(User);

        //    if (user == null)
        //    {
        //        return NotFound();
        //    }

        //    if (model.Photo == null)
        //    {
        //        model.Photo = user.Photo;
        //    }

        //    var result = await _profileService.UpdateUserAsync(user, model);

        //    if (!result)
        //    {
        //        ModelState.AddModelError(string.Empty, "Unable to update user due to concurrency issues.");
        //        return View("Index", model);
        //    }

        //    return RedirectToAction("Index");
        //}

        //public async Task<IActionResult> SearchServices(string category, string query)
        //{
        //    ViewBag.Categories = await _bookingService.GetCategoriesAsync();

        //    List<Service> services = await _bookingService.GetServicesAsync(category, query);

        //    return View(services);
        //}
        //public async Task<IActionResult> BookAgain(int ServiceId)
        //{
        //    Service service = await _bookingService.GetRebookingService(ServiceId);
        //    List<Service> services = new List<Service> { service };
        //    return View("SearchServices",services);
        //}
        //public async Task<IActionResult> LoadServiceDetailsPartial(int id)
        //{
        //    var model = await _bookingService.GetServiceDetailsAsync(id);
        //    if (model == null)
        //    {
        //        return NotFound();
        //    }

        //    ViewBag.bookingDate = DateTime.Now;
        //    return PartialView("_ServiceDetailsPartial", model);
        //}

        //public async Task<IActionResult> MyBookings(string statusFilter)
        //{
        //    var user = await _profileService.GetUserAsync(User);
        //    var bookings = await _bookingService.GetMyBookingsAsync(user.Id);

        //    if(statusFilter != "ALL")
        //    {
        //        if (Enum.TryParse<BookingStatus>(statusFilter, true, out var bookingStatus))
        //        {
        //            bookings = bookings.FindAll(b => b.Status == bookingStatus);
        //            return View(bookings);
        //        }
        //    }
        //    if (bookings != null && bookings.Any())
        //    {
        //        await _bookingService.MarkCompletedBookingsAsync(bookings);
        //    }

        //    return View(bookings);
        //}
        //[Authorize]
        //[HttpPost]
        //public async Task<IActionResult> AddToCart(int serviceId, int quantity, DateTime bookingDate, int slotId)
        //{
            
        //    var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

        //    var success = await _cartService.AddToCartAsync(serviceId, quantity, bookingDate, userId,slotId);

        //    if (!success)
        //    {
        //        TempData["ErrorMessage"] = "Unable to add the service to the cart. Please check availability or try again.";
        //        return RedirectToAction("SearchServices", new { serviceId });
        //    }

        //    return RedirectToAction("Cart");
        //}
        
        //[HttpPost]
        //public async Task<IActionResult> RemoveFromCart(int serviceId)
        //{
        //    var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        //    if (userId == null)
        //    {
        //        return RedirectToAction("Login", "Account");
        //    }

        //    await _cartService.RemoveFromCartAsync(userId, serviceId);
        //    return RedirectToAction("Cart");
        //}
        
        //public async Task<IActionResult> Cart()
        //    {
        //    string userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        //    List<CartItemViewModel> cartItems = await _cartService.GetCartItemsAsync(userId);
        //    List<UserAddress> address = await _cartService.GetAddressAsync(userId);
        //    if (userId == null)
        //        {
        //            return RedirectToAction("Login", "Account"); 
        //        }
        //    CartViewModel model = new CartViewModel
        //    {
        //        CartItems = cartItems,
        //        Addresses = address

        //    };
        //        return View(model);
        //    }

        //[HttpPost]
        //public async Task<IActionResult> AddAddress(UserAddress address, string ReturnPage)
        //{
        //    string userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        //    var result = await _profileService.AddUserAddressAsync(address, userId);

        //    if (result)
        //    {
        //        TempData["SuccessMessage"] = "Address added successfully!";
        //    }
        //    else
        //    {
        //        TempData["ErrorMessage"] = "Error adding address.";
        //    }

        //    return RedirectToAction(ReturnPage == "Cart" ? "Cart" : "Index");
        //}


        //[HttpGet]
        //public async Task<IActionResult> EditAddress(int id)
        //{
        //    string userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        //    UserAddress address =await _profileService.GetAddressAsync(userId, id);

        //    if (address == null)
        //    {
        //        return NotFound();
        //    }

        //    return View(address);  
        //}

        //[HttpPost]
        //public async Task<IActionResult> EditAddress(UserAddress address)
        //{
            
        //    UserAddress existingAddress = await _profileService.GetAddressAsync(User.FindFirstValue(ClaimTypes.NameIdentifier), address.Id);
        //    _cache.Remove($"User_{User.FindFirstValue(ClaimTypes.NameIdentifier)}");
        //    if (existingAddress != null)
        //    {
        //        existingAddress.AddressLine1 = address.AddressLine1;
        //        existingAddress.AddressLine2 = address.AddressLine2;
        //        existingAddress.City = address.City;
        //        existingAddress.State = address.State;
        //        existingAddress.PostalCode = address.PostalCode;
        //        existingAddress.IsPrimary = address.IsPrimary;

        //        await _context.SaveChangesAsync();
        //        TempData["SuccessMessage"] = "Address updated successfully!";
        //    }

        //    return RedirectToAction("Index");
        //}

        //[HttpGet]
        //public async Task<IActionResult> DeleteAddress(int id)
        //{
        //    UserAddress existingAddress = await _profileService.GetAddressAsync(User.FindFirstValue(ClaimTypes.NameIdentifier), id);
        //    if (existingAddress == null)
        //    {
        //        return NotFound();
        //    }
        //    string userId = GetLoggedInUserId();
        //    _cache.Remove($"User_{User.FindFirstValue(ClaimTypes.NameIdentifier)}");
        //    _context.UserAddresses.Remove(existingAddress);
        //    _context.SaveChanges();
        //    return RedirectToAction("Index");
        //}















        //[HttpPost]
        //public async Task<IActionResult> AddAddress(UserAddress address, string ReturnPage)
        //{
        //    string userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        //    var result = await _profileService.AddUserAddressAsync(address, userId);

        //    TempData[result ? "SuccessMessage" : "ErrorMessage"] = result
        //        ? "Address added successfully!"
        //        : "Error adding address.";

        //    return RedirectToAction(ReturnPage == "Cart" ? "Cart" : "Index");
        //}

        //[HttpGet]
        //public async Task<IActionResult> EditAddress(int id)
        //{
        //    string userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        //    var address = await _profileService.GetAddressAsync(userId, id);

        //    if (address == null)
        //    {
        //        return NotFound();
        //    }

        //    return View(address);
        //}

        //[HttpPost]
        //public async Task<IActionResult> EditAddress(UserAddress address)
        //{
        //    string userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        //    var result = await _profileService.UpdateAddressAsync(address, userId);

        //    TempData[result ? "SuccessMessage" : "ErrorMessage"] = result
        //        ? "Address updated successfully!"
        //        : "Error updating address.";

        //    return RedirectToAction("Index");
        //}

        //[HttpGet]
        //public async Task<IActionResult> DeleteAddress(int id)
        //{
        //    string userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        //    var result = await _profileService.DeleteAddressAsync(userId, id);

        //    TempData[result ? "SuccessMessage" : "ErrorMessage"] = result
        //        ? "Address deleted successfully!"
        //        : "Error deleting address.";

        //    return RedirectToAction("Index");
        //}




        //[HttpPost]
        //public async Task<IActionResult> Checkout(int AddressId)
        //{

        //    string userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        //    User user =await _profileService.GetUserByIdAsync(userId);
        //    if (userId == null)
        //    {
        //        return RedirectToAction("Login", "Account");
        //    }

        //    List<CartItemViewModel> cartItems = await _cartService.GetCartItemsAsync(userId);
        //    UserAddress existingAddress = user.Addresses.FirstOrDefault(a => a.Id == AddressId);
        //    List<Slot> selectedSlot = await _bookingService.GetSlotsbyIdAsync(cartItems);

        //    PaymentViewModel model = new PaymentViewModel
        //    {
        //        cartItems = cartItems,
        //        AddressId = AddressId,
        //        User = user,
        //        Address = existingAddress,
        //        slots=selectedSlot,

        //    };

        //    if (cartItems == null || !cartItems.Any())
        //    {
        //        return RedirectToAction("Cart");
        //    }
        //    return View(model);
        //}

        //[HttpPost]
        //public async Task<IActionResult> ProcessPayment([FromBody]PaymentViewModel model)
        //{

        //    var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;


        //    if (string.IsNullOrEmpty(userId))
        //    {
        //        return RedirectToAction("Login", "Account");
        //    }

        //    var paymentSuccessful = await _cartService.ProcessPaymentAsync(userId,model.AddressId);

        //    if (!paymentSuccessful)
        //    {
        //        return RedirectToAction("Cart");
        //    }
        //    foreach (var cartItem in model.cartItems) 
        //    {
        //        await BookSlot(cartItem.SlotId);
        //    }

        //    return View("PaymentConfirmation");
        //}
        //public IActionResult PaymentConfirmation()
        //{
        //    return View();
        //}


        //[HttpPost]
        //public async Task<IActionResult> CancelBooking(int bookingId, string cancellationReason)
        //{

        //    var result = await _bookingService.CancelBookingAsync(bookingId, cancellationReason);

        //    if (!result)
        //    {
        //        return NotFound("Booking not found or already canceled.");
        //    }


        //    return RedirectToAction("MyBookings");

        //}


        //public async Task<IActionResult> GetRescheduleModal(int bookingId)
        //{
        //    var model = await _bookingService.GetRescheduleViewModelAsync(bookingId);

        //    if (model == null)
        //    {
        //        return NotFound(); 
        //    }

        //    return PartialView("_RescheduleViewModel", model);
        //}

        //[HttpPost]
        //public async Task<IActionResult> RescheduleBooking(RescheduleViewModel model)
        //{
        //    var success = await _bookingService.RescheduleBookingAsync(model);

        //    if (!success)
        //    {
        //        return NotFound("Booking not found.");
        //    }

        //    return RedirectToAction("MyBookings"); 
        //}
        //[HttpPost]
        //public async Task<IActionResult> SubmitReview(int bookingId, int serviceId, string reviewText, int rating,string UserId)
        //{
        //    User user = await _profileService.GetUserByIdAsync(UserId);

        //    try
        //    {
        //        _reviewService.SubmitReview(bookingId, serviceId, reviewText, rating, user.UserName);
        //        TempData["SuccessMessage"] = "Your review has been submitted successfully.";
        //    }
        //    catch (Exception ex)
        //    {
        //        TempData["ErrorMessage"] = $"Error: {ex.Message}";
        //    }

        //    return RedirectToAction("MyBookings");
        //}

        //private string GetLoggedInUserId()
        //{

        //    var userId = User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        //    return userId != null ? userId : null;
        //}


        //[HttpPost("api/cart/addServices")]
        //public IActionResult AddServicesToCart([FromBody] List<int> services)
        //{
        //    var userId = GetLoggedInUserId();
        //    if (userId == null)
        //    {
        //        return Unauthorized();
        //    }

        //    foreach (var serviceId in services)
        //    {
        //        Cart cartItem = new Cart
        //        {
        //            UserId = userId,
        //            ServiceId = serviceId,
        //            AddedDate = DateTime.Now
        //        };
        //        _context.Carts.Add(cartItem);
        //    }
        //    _context.SaveChanges();
        //    return Ok();
        //}


        //[HttpGet]
        //public async Task<IActionResult> ViewAvailableSlots(int providerId, DateTime date, decimal serviceDuration)
        //{

        //    TimeSpan parsedServiceDuration = TimeSpan.FromHours((double)serviceDuration);

        //    try
        //    {
        //        var slots = await _providerService.GetAvailableSlotsAsync(providerId, date, parsedServiceDuration);
        //        return PartialView("_AvailableSlotsPartial", slots);
        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest(ex.Message);
        //    }
        //}

        //[HttpPost]
        //public async Task<IActionResult> BookSlot(int slotId)
        //{
        //    var slot = await _providerService.BookSlotAsync(slotId);

        //    if (slot != null)
        //    {
        //        return RedirectToAction("BookingConfirmation");
        //    }

        //    return RedirectToAction("Error");
        //}
    }
}
