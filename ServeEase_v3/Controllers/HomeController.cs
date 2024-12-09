using System.Diagnostics;

namespace ServeEase_v3.Controllers
{
    public class HomeController : BaseController
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;
        private readonly UserManager<User> _userManager;
        private readonly IProviderService _providerService;
        public HomeController(ILogger<HomeController> logger,ApplicationDbContext context, CategoryService categoryService, UserManager<User> UserManager, IProviderService providerService) : base(categoryService)
        {
            _logger = logger;
            _context = context;
            _userManager = UserManager;
            _providerService = providerService;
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
            var image = await _providerService.GetServiceImageAsync(serviceName);
            if (image != null)
            {
                return File(image, "image/jpeg");
            }

            return NotFound();
        }
    }
}
