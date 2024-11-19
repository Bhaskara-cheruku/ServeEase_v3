using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ServeEase_v3.Data;
using ServeEase_v3.Models;

namespace ServeEase_v3.Controllers
{
    public class ProviderController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProviderController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult ProviderRegistration(string userId)
        {
            var model = new ProviderViewModel
            {
                UserId = userId
            };
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> ProviderRegistration(ProviderViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Create the new Provider entity
                var provider = new Provider
                {
                    UserId = model.UserId,
                    BusinessName = model.BusinessName,
                    IsApproved = false // Assuming default is not approved
                };

                _context.Add(provider);
                await _context.SaveChangesAsync();

                // Redirect to add services
                return RedirectToAction("AddServices", new { providerId = provider.Id });
            }
            return View(model);
        }

        [HttpGet]
        public IActionResult AddServices(int providerId)
        {
            var model = new ServiceViewModel
            {
                ProviderId = providerId
            };
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> AddServices(ServiceViewModel model)
        {
            if (ModelState.IsValid)
            {
                var service = new Service
                {
                    ServiceName = model.ServiceName,
                    Price = model.Price,
                    ProviderId = model.ProviderId
                };

                _context.Add(service);
                await _context.SaveChangesAsync();

                return RedirectToAction("ProviderDashboard", new { providerId = model.ProviderId });
            }
            return View(model);
        }

        [Route("Provider/ProviderDashboard/{providerId}")]
        public IActionResult ProviderDashboard(int providerId)
        {
            
            var provider = _context.Providers
                .Include(p => p.Services) 
                .FirstOrDefault(p => p.Id == providerId);

            if (provider == null)
            {
                return NotFound(); 
            }

            var user = _context.Users.FirstOrDefault(u => u.Id == provider.UserId);

            if (user == null)
            {
                return NotFound(); // User not found
            }

            // Create the ViewModel
            var model = new ProviderDashboardViewModel
            {
                ProviderId = provider.Id,
                BusinessName = provider.BusinessName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                Address = $"{user.Street}, {user.City}, {user.State}, {user.PostalCode}", // Replace fields as per your schema
                IsApproved = provider.IsApproved,
                Services = provider.Services?.Select(s => new ServiceViewModel
                {
                    ServiceName = s.ServiceName,
                    Price = s.Price
                }).ToList() ?? new List<ServiceViewModel>()
            };

            return View(model);
        }


    }
}
