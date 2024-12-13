using Microsoft.AspNetCore.Mvc;

namespace ServeEase_v3.Controllers
{
    public class BookingController : BaseController
    {

        private readonly IBookingService _bookingService;
        private readonly UserProfileService _profileService;
        private readonly ICartService _cartService;
        private readonly IProviderService _providerService;
        public BookingController(IBookingService bookingService, CategoryService categoryService, UserProfileService profileService, ICartService cartService, IProviderService providerService)
            : base(categoryService, profileService)
        {
            _bookingService = bookingService;
            _profileService = profileService;
            _cartService = cartService;
            _providerService = providerService;
        }
        public async Task<IActionResult> MyBookings(string statusFilter)
        {
            var user = await _profileService.GetUserAsync(User);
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

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;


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

            return View("PaymentConfirmation");
        }
        public IActionResult PaymentConfirmation()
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
