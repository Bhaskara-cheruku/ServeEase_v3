using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ServeEase_v3.Models;
using ServeEase_v3.Services;

namespace ServeEase_v3.Controllers
{
    public class BookingController : BaseController
    {

        private readonly IBookingService _bookingService;
        private readonly UserProfileService _profileService;
        private readonly ICartService _cartService;
        private readonly IProviderService _providerService;
        private readonly NotificationService _notificationService;
        private readonly TwilioService _twilioService;
        public BookingController(IBookingService bookingService, CategoryService categoryService, UserProfileService profileService, ICartService cartService, IProviderService providerService,NotificationService notificationService, TwilioService twilioService)
            : base(categoryService, profileService)
        {
            _bookingService = bookingService;
            _profileService = profileService;
            _cartService = cartService;
            _providerService = providerService;
            _notificationService = notificationService;
            _twilioService = twilioService;
        }
        [HttpGet]
        public async Task<IActionResult> MyBookings(string statusFilter,int? flag)
        {
            var user = await _profileService.GetUserAsync(User);

            if (flag == 1)
            {
                string userId = user.Id;
                var cartItemsJson = HttpContext.Session.GetString("CartItems");

                if (!string.IsNullOrEmpty(cartItemsJson))
                {
                    var cartItems = JsonConvert.DeserializeObject<List<CartItemViewModel>>(cartItemsJson);

                    if (cartItems != null)
                    {
                        foreach (var cartItem in cartItems)
                        {
                            string message = $"Your Booking - {cartItem.ServiceName} has successfully been booked.";
                            await _notificationService.Notify(userId, message);
                        }
                    }
                }
            }

            var bookings = await _bookingService.GetMyBookingsAsync(user.Id);

            if (statusFilter != "ALL")
            {
                if (Enum.TryParse<BookingStatus>(statusFilter, true, out var bookingStatus))
                {
                    bookings = bookings.FindAll(b => b.Status == bookingStatus);
                    return View(bookings);
                }
            }
            if (bookings != null && bookings.Any())
            {
                await _bookingService.MarkCompletedBookingsAsync(bookings);
            }

            return View(bookings);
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
        public async Task<IActionResult> ProcessPayment([FromBody] PaymentViewModel model)
        {

            string userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            User user = await _profileService.GetUserAsync(User);
            HttpContext.Session.SetString("CartItems", JsonConvert.SerializeObject(model.cartItems));

            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "Account");
            }

            var paymentSuccessful = await _cartService.ProcessPaymentAsync(userId, model.AddressId);

            if (!paymentSuccessful)
            {
                return RedirectToAction("Cart");
            }
            foreach (var cartItem in model.cartItems)
            {
                await BookSlot(cartItem.SlotId);
            }
            string message = "Your booking has been successfully completed. Thank you!";
            await _twilioService.MakeCallAsync("+91"+user.PhoneNumber, message);

            string sms = $"Your booking has been successfully Done .  from  Team Serve Ease.....";
            await _twilioService.SendSmsAsync(user.PhoneNumber, sms);
            return View("PaymentConfirmation");
        }
        public async Task<IActionResult> PaymentConfirmation()
        {
            
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> BookSlot(int slotId)
        {
            var slot = await _providerService.BookSlotAsync(slotId);

            if (slot != null)
            {
                return RedirectToAction("BookingConfirmation");
            }

            return RedirectToAction("Error");
        }

        [HttpGet]
        public async Task<IActionResult> ViewAvailableSlots(int providerId, DateTime date, decimal serviceDuration)
        {

            TimeSpan parsedServiceDuration = TimeSpan.FromHours((double)serviceDuration);

            try
            {
                var slots = await _providerService.GetAvailableSlotsAsync(providerId, date, parsedServiceDuration);
                return PartialView("_AvailableSlotsPartial", slots);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

    }
}
