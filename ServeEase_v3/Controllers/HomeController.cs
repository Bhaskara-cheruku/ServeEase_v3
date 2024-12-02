using System.Diagnostics;
using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ServeEase_v3.Data;
using ServeEase_v3.Models;
using ServeEase_v3.Services;

namespace ServeEase_v3.Controllers
{
    public class HomeController : BaseController
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;
        private readonly UserManager<User> _userManager;

        public HomeController(ILogger<HomeController> logger,ApplicationDbContext context, CategoryService categoryService, UserManager<User> UserManager) : base(categoryService)
        {
            _logger = logger;
            _context = context;
            _userManager = UserManager;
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
    }
}
