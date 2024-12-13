using Microsoft.AspNetCore.Mvc;

namespace ServeEase_v3.Controllers
{
    public class ReviewController : BaseController
    {
        private readonly IReviewService _reviewService;
        private readonly UserProfileService _profileService;

        public ReviewController(IReviewService reviewService, CategoryService categoryService, UserProfileService profileService)
            : base(categoryService, profileService)
        {
            _reviewService = reviewService;
            _profileService = profileService;
        }

        [HttpPost]
        public async Task<IActionResult> SubmitReview(int bookingId, int serviceId, string reviewText, int rating, string UserId)
        {
            User user = await _profileService.GetUserByIdAsync(UserId);

            try
            {
                _reviewService.SubmitReview(bookingId, serviceId, reviewText, rating, user.UserName);
                TempData["SuccessMessage"] = "Your review has been submitted successfully.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error: {ex.Message}";
            }

            return RedirectToAction("MyBookings","Booking");
        }
    }
}
