using Microsoft.AspNetCore.Mvc;

namespace ServeEase_v3.Controllers
{
    public class ServiceController : BaseController
    {
        private readonly IBookingService _bookingService;

        public ServiceController(IBookingService bookingService, CategoryService categoryService,UserProfileService userProfileService)
            : base(categoryService, userProfileService)
        {
            _bookingService = bookingService;
        }
        public async Task<IActionResult> SearchServices(string category, string query, decimal? minPrice, decimal? maxPrice, string sortBy, string location, int? radius)
        {
            ViewBag.Categories = await _bookingService.GetCategoriesAsync();

            List<Service> services = await _bookingService.GetServicesAsync(category, query, minPrice, maxPrice, sortBy, location, radius);

            return View(services);
        }
        public async Task<IActionResult> BookAgain(int ServiceId)
        {
            Service service = await _bookingService.GetRebookingService(ServiceId);
            List<Service> services = new List<Service> { service };
            return View("SearchServices", services);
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
    }
}
