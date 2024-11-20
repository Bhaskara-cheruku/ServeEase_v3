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
                var provider = new Provider
                {
                    UserId = model.UserId,
                    BusinessName = model.BusinessName,
                    IsApproved = false 
                };

                _context.Add(provider);
                await _context.SaveChangesAsync();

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
                if (model.Image == null)
                {
                    ModelState.AddModelError("Image", "Please upload an image.");
                    return View(model); // Optionally, return the view with the model to display the error message
                }

                byte[] imageBytes = null;

                using (var memoryStream = new MemoryStream())
                {
                    await model.Image.CopyToAsync(memoryStream);
                    imageBytes = memoryStream.ToArray();
                }

                var service = new Service
                {
                    ServiceName = model.ServiceName,
                    Price = model.Price,
                    Category=model.Category,
                    Description=model.Description,
                    ProviderId = model.ProviderId,
                    OriginalPrice=model.Price,
                    Image=imageBytes
                };
                if (model.Image != null)
                
                _context.Add(service);
                await _context.SaveChangesAsync();

                return RedirectToAction("ProviderDashboard", new { providerId = model.ProviderId });
            }
            return Ok(ModelState);
        }
        [HttpGet("Service/GetServiceImage/{serviceName}")]
        public async Task<IActionResult> GetServiceImage(string serviceName)
        {
            var service = await _context.Services
                .FirstOrDefaultAsync(s => s.ServiceName == serviceName);

            if (service?.Image != null)
            {
                return File(service.Image, "image/jpeg");
            }

            return NotFound();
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
                return NotFound(); 
            }

            var model = new ProviderDashboardViewModel
            {
                ProviderId = provider.Id,
                UserId=provider.UserId,
                BusinessName = provider.BusinessName,
                Username = user.UserName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                Address = $"{user.Street}, {user.City}, {user.State}, {user.PostalCode}", 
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
