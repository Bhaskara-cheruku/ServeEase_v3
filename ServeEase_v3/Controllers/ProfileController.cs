using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ServeEase_v3.Data;
using ServeEase_v3.Models;
using ServeEase_v3.Services;
namespace ServeEase_v3.Controllers
{
    public class ProfileController : BaseController
    {
        private readonly UserProfileService _profileService;
        private readonly ApplicationDbContext _context;
        public ProfileController(UserProfileService profileService, ApplicationDbContext context, CategoryService categoryService): base(categoryService)
        {
            _profileService = profileService;
            _context = context;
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
        public IActionResult SearchServices(string category, string query)
        {
            // Fetch distinct categories for dropdown
            ViewBag.Categories = _context.Services.Select(s => s.Category).Distinct().ToList();

            // Query services based on category and search input
            var services = _context.Services.AsQueryable();

            if (!string.IsNullOrEmpty(category))
            {
                services = services.Where(s => s.Category == category);
            }

            if (!string.IsNullOrEmpty(query))
            {
                services = services.Where(s => s.ServiceName.Contains(query) || s.Description.Contains(query));
            }

            return View(services.ToList());
        }


        public IActionResult LoadServiceDetailsPartial(int id)
        {
            var service = _context.Services.Include(s => s.Provider).FirstOrDefault(s => s.Id == id);

            if (service == null)
            {
                return NotFound();
            }

            return PartialView("_ServiceDetailsPartial", service);
        }

        [HttpPost]
        public IActionResult AddToCart(int serviceId)
        {
            TempData["SuccessMessage"] = "Service added to cart successfully!";
            return RedirectToAction("Index"); // Redirect to the cart page
        }

    }
}
