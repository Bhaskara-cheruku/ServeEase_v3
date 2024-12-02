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
            if (!ModelState.IsValid)
            {
                return View(model);
            }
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
            ViewBag.Categories = await _bookingService.GetCategoriesAsync();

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
            
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            var success = await _cartService.AddToCartAsync(serviceId, quantity, bookingDate, userId);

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
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                var cartItems = await _cartService.GetCartItemsAsync(userId);
            if (userId == null)
                {
                    return RedirectToAction("Login", "Account"); // Redirect to login if user is not authenticated
                }

                return View(cartItems);
            }
        [HttpPost]
        public async Task<IActionResult> Checkout()
        {
            
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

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
            

            var result = await _bookingService.CancelBookingAsync(bookingId, cancellationReason);

            if (!result)
            {
                return NotFound("Booking not found or already canceled.");
            }

            
            return RedirectToAction("MyBookings");

        }

     
        public async Task<IActionResult> GetRescheduleModal(int bookingId)
        {
            var model = await _bookingService.GetRescheduleViewModelAsync(bookingId);

            if (model == null)
            {
                return NotFound(); 
            }

            return PartialView("_RescheduleViewModel", model);
        }

        [HttpPost]
        public async Task<IActionResult> RescheduleBooking(RescheduleViewModel model)
        {
            var success = await _bookingService.RescheduleBookingAsync(model);

            if (!success)
            {
                return NotFound("Booking not found.");
            }

            return RedirectToAction("MyBookings"); 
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

        private string GetLoggedInUserId()
        {
            
            var userId = User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return userId != null ? userId : null;
        }


        [HttpPost("api/cart/addServices")]
        public IActionResult AddServicesToCart([FromBody] List<int> services)
        {
            var userId = GetLoggedInUserId();
            if (userId == null)
            {
                return Unauthorized();
            }

            foreach (var serviceId in services)
            {
                Cart cartItem = new Cart
                {
                    UserId = userId,
                    ServiceId = serviceId,
                    AddedDate = DateTime.Now
                };
                _context.Carts.Add(cartItem);
            }
            _context.SaveChanges();
            return Ok();
        }


    }
}
