using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using ServeEase_v3.Data;
using ServeEase_v3.Models;
using ServeEase_v3.Services;
using ServeEase_v3.Services.Interfaces;
using System.Security.Claims;
namespace ServeEase_v3.Controllers
{
    public class ProfileController : BaseController
    {
        private readonly UserProfileService _profileService;
        private readonly ApplicationDbContext _context;
        private readonly IBookingService _bookingService;
        private readonly ICartService _cartService;
        private readonly IReviewService _reviewService;
        public ProfileController(IBookingService bookingService, IReviewService reviewService, ICartService cartService, UserProfileService profileService, ApplicationDbContext context, CategoryService categoryService): base(categoryService)
        {
            _profileService = profileService;
            _context = context;
            _bookingService = bookingService;
            _cartService = cartService;
            _reviewService = reviewService;
        }
        public async Task<IActionResult> Index()
        {
            var user = await _profileService.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            return View(user);
        }
        [HttpGet("Profile/GetProfilePicture/{userId}")]
        public async Task<IActionResult> GetProfilePicture(string userId)
        {
            var user = await _profileService.GetUserByIdAsync(userId);
            if (user?.Photo != null)
            {
                return File(user.Photo, "image/jpeg");
            }
            return NotFound();
        }
        [HttpGet]
        public async Task<IActionResult> Edit()
        {
            var user = await _profileService.GetUserAsync(User);
            if (user == null)
            {
                return NotFound();
            }

            return PartialView("_EditFormPartial", user);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(User model)
        {
            var user = await _profileService.GetUserAsync(User);
            if (model.Photo == null)
            {
                model.Photo = user.Photo;
            }
            if (!ModelState.IsValid)
            {
                return Ok(ModelState);
            }

            if (user == null)
            {
                return NotFound();
            }
            
            var result = await _profileService.UpdateUserAsync(user, model);

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }

                return View("Index", model);
            }

            return Redirect("Index");
        }
        public async Task<IActionResult> SearchServices(string category, string query)
        {
            // Fetch distinct categories for dropdown
            ViewBag.Categories = await _bookingService.GetCategoriesAsync();

            // Query services based on category and search input
            var services = await _bookingService.GetServicesAsync(category, query);

            return View(services);
        }
        public async Task<IActionResult> LoadServiceDetailsPartial(int id)
        {
            var model = await _bookingService.GetServiceDetailsAsync(id);
            if (model == null)
            {
                return NotFound();
            }

            ViewBag.bookingDate = DateTime.Now;
            return PartialView("_ServiceDetailsPartial", model);
        }

        public async Task<IActionResult> MyBookings(string statusFilter)
        {
            //var user = await _profileService.GetUserAsync(User);
            //var bookings = await _context.Bookings
            //    .Include(b => b.Service)
            //    .Where(b => b.UserId == user.Id)
            //    .ToListAsync();
            //foreach (var booking in bookings)
            //{
            //    if (booking.BookingDate < DateTime.Now.Date && booking.Status != "Completed")
            //    {
            //        booking.Status = "Completed";
            //    }

            //}
            //await _context.SaveChangesAsync();

            //return View(bookings);
            var user = await _profileService.GetUserAsync(User);
            var bookings = await _bookingService.GetMyBookingsAsync(user.Id);

            if(statusFilter != "ALL")
            {
                bookings = bookings.FindAll(b => b.Status == statusFilter);
                return View(bookings);
            }
            await _bookingService.MarkCompletedBookingsAsync(bookings);
            return View(bookings);
        }
        [HttpPost]
        public async Task<IActionResult> AddToCart(int serviceId, int quantity, DateTime bookingDate)
        {
            //var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            //var service = await _context.Services.Include(s => s.Provider).FirstOrDefaultAsync(s => s.Id == serviceId);
            //if (string.IsNullOrEmpty(userId))
            //{
            //    return RedirectToAction("Login", "Account");
            //}
            //if (service == null)
            //    return NotFound();

            //var isAvailable = await _bookingService.IsServiceAvailableAsync(service.ProviderId, bookingDate);
            //if (!isAvailable)
            //{
            //    ViewBag.ErrorMessage = "The service is not available on the selected date.";
            //    return RedirectToAction("SearchServices", new {service.Category , service.ServiceName});
            //}

            //// Check if the item already exists in the cart
            //var existingCartItem = await _context.Carts
            //    .FirstOrDefaultAsync(c => c.ServiceId == serviceId && c.UserId == userId);

            //if (existingCartItem != null)
            //{
            //    // Update the quantity if the item already exists
            //    existingCartItem.Quantity += quantity;
            //    _context.Carts.Update(existingCartItem);
            //}
            //else
            //{
            //    // Add a new item to the cart
            //    var newCartItem = new Cart
            //    {
            //        ServiceId = serviceId,
            //        UserId = userId,
            //        Quantity = quantity,
            //        AddedDate = DateTime.UtcNow,
            //        ServiceDate = bookingDate
            //    };

            //    await _context.Carts.AddAsync(newCartItem);
            //}

            //await _context.SaveChangesAsync();

            //return RedirectToAction("Cart"); 
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            var success = await _cartService.AddToCartAsync(serviceId, quantity, bookingDate, userId);

            if (!success)
            {
                TempData["ErrorMessage"] = "Unable to add the service to the cart. Please check availability or try again.";
                return RedirectToAction("SearchServices", new { serviceId });
            }

            return RedirectToAction("Cart");
        }
        //[HttpPost]
        //public async Task<IActionResult> BookService(int serviceId, DateTime bookingDate)
        //{
        //    var service = await _context.Services.Include(s => s.Provider).FirstOrDefaultAsync(s => s.Id == serviceId);
        //    if (service == null)
        //        return NotFound();

        //    var isAvailable = await IsServiceAvailable(service.ProviderId, bookingDate);
        //    if (!isAvailable)
        //    {
        //        ViewBag.ErrorMessage = "The service is not available on the selected date.";
        //        return View("BookService", new Tuple<int, DateTime>(serviceId, bookingDate));
        //    }


        //    var booking = new Booking
        //    {
        //        ServiceId = serviceId,
        //        BookingDate = bookingDate,
        //        UserId = User.Identity.Name, // Assuming you have authentication
        //        Status = "Pending"
        //    };

        //    _context.Bookings.Add(booking);
        //    await _context.SaveChangesAsync();

        //    return RedirectToAction("MyBookings"); // Redirect to the user's bookings page
        //}
        //public async Task<List<CartItemViewModel>> GetCartItemsAsync(string userId)
        //{
        //    var cartItems = await _context.Carts
        //        .Where(c => c.UserId == userId)
        //        .Join(
        //            _context.Services,
        //            cart => cart.ServiceId,
        //            service => service.Id,
        //            (cart, service) => new CartItemViewModel
        //            {
        //                CartId = cart.Id,
        //                ServiceId = service.Id,
        //                ServiceName = service.ServiceName,
        //                Price = service.Price,
        //                Quantity = cart.Quantity
        //            })
        //        .ToListAsync();

        //    return cartItems;
        //}
        //public async Task RemoveFromCart(string userId, int serviceId)
        //{
        //    var cartItem = await _context.Carts
        //        .FirstOrDefaultAsync(c => c.UserId == userId && c.ServiceId == serviceId);

        //    if (cartItem != null)
        //    {
        //        _context.Carts.Remove(cartItem);
        //        await _context.SaveChangesAsync();

        //    }
        //}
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
        //public async Task ClearCart(string userId)
        //{
        //    var cartItems = _context.Carts.Where(c => c.UserId == userId);
        //    //_context.Carts.RemoveRange(cartItems);
        //    foreach(var items in cartItems)
        //    {
        //        _context.Carts.Remove(items);
        //    }
        //    await _context.SaveChangesAsync();
        //}
        public async Task<IActionResult> Cart()
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                var cartItems = await _cartService.GetCartItemsAsync(userId);
            if (userId == null)
                {
                    return RedirectToAction("Login", "Account"); // Redirect to login if user is not authenticated
                }

                 // Fetch cart items
                return View(cartItems);
            }
        [HttpPost]
        public async Task<IActionResult> Checkout()
        {
            //var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            //var CartItems =_context.Carts.
            //    Include(c => c.service)
            //    .Where(c => c.UserId == userId).ToList();
            //if (userId == null)
            //{
            //    return RedirectToAction("Login", "Account");
            //}
            //if (CartItems == null || !CartItems.Any())
            //{
            //    return RedirectToAction("Cart");
            //}
            //var model = CartItems.Select(c => new CartItemViewModel
            //{
            //    ServiceId=c.ServiceId,
            //    CartId=c.Id,
            //    ServiceName = c.service.ServiceName,
            //    Price = c.service.Price,
            //    Quantity = c.Quantity,
            //    ServiceDate = c.ServiceDate
            //}
            //).ToList();
            //return View(model);
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // Call the service to get cart items for the user
            var cartItems = await _cartService.GetCartItemsForCheckoutAsync(userId);

            if (cartItems == null || !cartItems.Any())
            {
                return RedirectToAction("Cart");
            }

            return View(cartItems);
        }

        [HttpPost]
        public async Task<IActionResult> ProcessPayment()
        {
            //    var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;


            //    if (userId == null)
            //    {
            //        return RedirectToAction("Login", "Account");
            //    }

            //    var cartItems = _context.Carts
            //.Where(c => c.UserId == userId)
            //.Include(c => c.service) 
            //.ToList();
            //    if (cartItems == null || !cartItems.Any())
            //    {
            //        return RedirectToAction("Cart");
            //    }
            //    foreach (var cartItem in cartItems)
            //    {
            //        var booking = new Booking
            //        {
            //            ServiceId = cartItem.ServiceId,
            //            Service = cartItem.service,
            //            UserId = userId,
            //            BookingDate = cartItem.ServiceDate,
            //            Status = "Confirmed",
            //            CancellationReason = "Null"
            //        };

            //        _context.Bookings.Add(booking);
            //        _context.SaveChanges();
            //    }
            //    _cartService.ClearCartAsync(userId);
            //    return View("PaymentConfirmation");

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "Account");
            }

            var paymentSuccessful = await _cartService.ProcessPaymentAsync(userId);

            if (!paymentSuccessful)
            {
                return RedirectToAction("Cart");
            }

            return View("PaymentConfirmation");
        }

        [HttpPost]
        public async Task<IActionResult> CancelBooking(int bookingId, string cancellationReason)
        {
            //var booking = await _context.Bookings.FindAsync(bookingId);
            //if (booking == null || booking.IsCanceled)
            //{
            //    return NotFound("Booking not found or already canceled.");
            //}

            //// Update booking status
            //booking.IsCanceled = true;
            //booking.CancellationReason = cancellationReason;
            //booking.CanceledAt = DateTime.Now;
            //booking.Status = "Canceled";

            //_context.Bookings.Update(booking);
            //await _context.SaveChangesAsync();

            ////TempData["Message"] = "Booking canceled successfully.";
            //return RedirectToAction("MyBookings");

            var result = await _bookingService.CancelBookingAsync(bookingId, cancellationReason);

            if (!result)
            {
                return NotFound("Booking not found or already canceled.");
            }

            // TempData["Message"] = "Booking canceled successfully.";
            return RedirectToAction("MyBookings");

        }

        //public IActionResult GetRescheduleModal(int bookingId)
        //{
        //    // Fetch the booking and service details
        //    var booking = _context.Bookings
        //        .Include(b => b.Service)
        //        .FirstOrDefault(b => b.Id == bookingId);

        //    if (booking == null)
        //        return NotFound();

        //    // Prepare the ViewModel
        //    var model = new RescheduleViewModel
        //    {
        //        BookingId = booking.Id,
        //        ServiceName = booking.Service.ServiceName,
        //        AvailableDates = _context.Availabilities
        //            .Where(a => a.ProviderId == booking.Service.ProviderId)
        //            .Select(a => a.AvailableDate)
        //            .ToList()
        //    };

        //    return PartialView("_RescheduleViewModel", model);
        //}
        //[HttpPost]
        //public IActionResult RescheduleBooking(RescheduleViewModel model)
        //{
        //        var booking = _context.Bookings.FirstOrDefault(b => b.Id == model.BookingId);
        //        if (booking != null)
        //        {
        //            booking.BookingDate = model.SelectedDate ?? booking.BookingDate;
        //            _context.SaveChanges();
        //        }
        //        return RedirectToAction("MyBookings");

        //}
        public async Task<IActionResult> GetRescheduleModal(int bookingId)
        {
            var model = await _bookingService.GetRescheduleViewModelAsync(bookingId);

            if (model == null)
            {
                return NotFound(); // Booking not found
            }

            return PartialView("_RescheduleViewModel", model);
        }

        // RescheduleBooking method
        [HttpPost]
        public async Task<IActionResult> RescheduleBooking(RescheduleViewModel model)
        {
            var success = await _bookingService.RescheduleBookingAsync(model);

            if (!success)
            {
                return NotFound("Booking not found.");
            }

            return RedirectToAction("MyBookings"); // Redirect after successful reschedule
        }
        [HttpPost]
        public IActionResult SubmitReview(int bookingId, int serviceId, string reviewText, int rating)
        {
            try
            {
                _reviewService.SubmitReview(bookingId, serviceId, reviewText, rating);
                TempData["SuccessMessage"] = "Your review has been submitted successfully.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error: {ex.Message}";
            }

            return RedirectToAction("MyBookings");
        }

    }
}
