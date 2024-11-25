using System.Diagnostics;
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

        public HomeController(ILogger<HomeController> logger,ApplicationDbContext context, CategoryService categoryService) : base(categoryService)
        {
            _logger = logger;
            _context = context;
        }

        public IActionResult Index()
        {
            ViewBag.Categories = _context.Services.Select(s => s.Category).Distinct().ToList();
            return View();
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
    }
}
