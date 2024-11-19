using Microsoft.AspNetCore.Mvc;
using ServeEase_v3.Models;
using ServeEase_v3.Services;
namespace ServeEase_v3.Controllers
{
    public class ProfileController : Controller
    {
        private readonly UserProfileService _profileService;

        public ProfileController(UserProfileService profileService)
        {
            _profileService = profileService;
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
                return Ok(ModelState);
            }

            var user = await _profileService.GetUserAsync(User);
            if (user == null)
            {
                return NotFound();
            }
            if(model.Photo == null)
            {
                model.Photo = user.Photo;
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

    }
}
