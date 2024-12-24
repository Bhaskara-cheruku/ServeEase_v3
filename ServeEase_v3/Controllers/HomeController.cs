using System.Diagnostics;

namespace ServeEase_v3.Controllers
{
    public class HomeController : BaseController
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;
        private readonly UserManager<User> _userManager;
        private readonly IProviderService _providerService;
        private readonly UserProfileService _profileService;
        private readonly IServiceManagementService _serviceManagementService;
        public HomeController(ILogger<HomeController> logger,ApplicationDbContext context, CategoryService categoryService, UserManager<User> UserManager, IProviderService providerService,UserProfileService userProfileService, IServiceManagementService serviceManagementService) : base(categoryService, userProfileService)
        {
            _logger = logger;
            _context = context;
            _userManager = UserManager;
            _providerService = providerService;
            _profileService = userProfileService;
            _serviceManagementService= serviceManagementService;
        }

        public IActionResult Index()
        {
            ViewBag.Categories = _context.Services.Select(s => s.Category).Distinct().ToList();
            return View();
        }
        public async Task <IActionResult> Route()
        {
            var user = await _userManager.GetUserAsync(User);
            var roles = User.FindAll(ClaimTypes.Role).Select(r => r.Value).ToList();
            if (roles.Contains("Admin"))
            {
                return RedirectToAction("ManageProviders", "Admin");
            }
            else if (roles.Contains("Provider"))
            {
                var provider = await _context.Providers.FirstOrDefaultAsync(p => p.UserId == user.Id.ToString());
                _logger.LogInformation($"Thread ID: {Thread.CurrentThread.ManagedThreadId} - Fetched service and reviews successfully.");
                if (provider != null)
                {
                    return RedirectToAction("ProviderDashboard", "Provider", new { id = provider.Id });
                }

            }
            return RedirectToAction("Index", "Home");
        }
            public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        public IActionResult Handle(int statusCode)
        {

            _logger.LogWarning($"Error with status code {statusCode} occurred.");

            return statusCode switch
            {
                404 => View("NotFound"),
                401 => View("AccessDenined"),
                403 => View("Forbidden"),
                500 => View("InternalServerError"),
                _ => View("Error1"),
            };
        }

        public IActionResult AboutUs()
        {
            return View();
        }
        public IActionResult TermsAndConditions()
        {
            return View();
        }

        [HttpGet("GetServiceImage")]
        public async Task<IActionResult> GetServiceImage(string serviceName)
        {
            Console.WriteLine("ServiceName: " + serviceName);
            var image = await _serviceManagementService.GetServiceImageAsync(serviceName);
            if (image != null)
            {
                return File(image, "image/jpeg");
            }

            return NotFound();
        }
        [HttpGet("UserProfile/GetProfilePicture/{userId}")]
        public async Task<IActionResult> GetProfilePicture(string userId)
        {
            User user = await _profileService.GetUserAsync(User);
            if (user?.Photo != null)
            {
                return File(user.Photo, "image/jpeg");
            }
            return NotFound();
        }

        public async Task<IActionResult> RecommendedServices()
        {
            var user = await _userManager.GetUserAsync(User);
            ViewBag.Message = "Most Booked Services";
            var recommendedServices = await _profileService.GetRecommendedServicesAsync(user.Id);
            return PartialView("_RecommendedServices", recommendedServices);
        }

        public async Task<IActionResult> DescriptionRecommended()
        {
            User user = await _userManager.GetUserAsync(User);
            ViewBag.Message = "Services Tailored to Your Interests";
            var recomendedServices = await _profileService.GetRecommendedServicesByDescriptionAsync(user.Id);
            return PartialView("_RecommendedServices", recomendedServices);
        }

        [Route("Home/GetProviderBasedRecommendationsAsync")]
        public async Task<IActionResult> GetProviderBasedRecommendationsAsync()
        {
            User user = await _userManager.GetUserAsync(User);
            ViewBag.Message = "Other Services Offered by Your Most Booked Provider";
            var recomendedServices = await _profileService.GetProviderBasedRecommendationsAsync(user.Id);
            return PartialView("_RecommendedServices", recomendedServices);
        }

        public async Task<IActionResult> PopularServices()
        {
            var popularServices = await _profileService.GetPopularServicesAsync();
            ViewBag.Message = "Most Popular Services";
            return PartialView("_RecommendedServices", popularServices);
        }

    }
}
