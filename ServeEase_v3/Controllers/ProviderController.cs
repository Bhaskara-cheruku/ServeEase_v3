using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ServeEase_v3.Data;
using ServeEase_v3.Models;
using System;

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
            var brands = _context.Brands
        .Select(b => new BrandViewModel
        {
            BrandId = b.Id,
            BrandName = b.Name
        }).ToList();

            var model = new ServiceViewModel
            {

                ProviderId = providerId,
                Brands = brands 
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
                    Image=imageBytes,
                    Brands=model.SelectedBrands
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
                    ServiceId = s.Id,
                    ServiceName = s.ServiceName,
                    Price = s.Price
                }).ToList() ?? new List<ServiceViewModel>()
            };

            return View(model);
        }
        [HttpPost]
        public IActionResult SaveBrands(List<int> selectedBrands)
        {
            

            return RedirectToAction("AddServices"); // Redirect to another action, or show a success message
        }
        public IActionResult ManageServices(int ProviderId)
        {
          
            var services = _context.Services.Where(s => s.ProviderId == ProviderId).ToList();

            ViewBag.Services = services;
            ViewBag.ProviderId = ProviderId;

            return View();
        }

        public async Task<IActionResult> DeleteService(int id)
        {
            var service = await _context.Services.FindAsync(id);
            if (service == null)
            {
                return NotFound();
            }

            _context.Services.Remove(service);
            await _context.SaveChangesAsync();
            return RedirectToAction("ManageServices", new { providerId = service.ProviderId });
        }
        [HttpGet]
        public async Task<IActionResult> EditService(int id)
        {
            var service = await _context.Services.FirstOrDefaultAsync(s => s.Id == id);
            if (service == null)
            {
                return NotFound();
            }

            var Brands = await _context.Brands.ToListAsync();
            List<BrandViewModel> existedBrands = new List<BrandViewModel>();
            foreach (var brands in Brands)
            {
                existedBrands.Add ( new BrandViewModel
                {
                    BrandId = brands.Id,
                    BrandName = brands.Name
                });
               }
            
            // Map service data to ViewModel
            var viewModel = new ServiceViewModel
            {
                ServiceId = service.Id,
                ProviderId = service.ProviderId,
                ServiceName = service.ServiceName,
                Category = service.Category,
                Description = service.Description,
                Price = service.Price,
                Brands = existedBrands,
                SelectedBrands = service.Brands // Already a list of integers
            };

            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> EditService(ServiceViewModel updatedService)
        {
            if (ModelState.IsValid)
            {
                var service = await _context.Services.FirstOrDefaultAsync(s => s.Id == updatedService.ServiceId);
                if (service == null)
                {
                    return NotFound();
                }

                // Update service properties
                service.ServiceName = updatedService.ServiceName;
                service.Category = updatedService.Category;
                service.Description = updatedService.Description;
                service.Price = updatedService.Price;

                // Update selected brands
                service.Brands = updatedService.SelectedBrands;

                // Handle image upload
                if (updatedService.Image != null)
                {
                    using var memoryStream = new MemoryStream();
                    await updatedService.Image.CopyToAsync(memoryStream);
                    service.Image = memoryStream.ToArray();
                }

                _context.Services.Update(service);
                await _context.SaveChangesAsync();

                return RedirectToAction("ManageServices", new { providerId = updatedService.ProviderId });
            }

            // Reload brands for the dropdown in case of validation errors
            updatedService.Brands = await _context.Brands
                .Select(b => new BrandViewModel { BrandId = b.Id, BrandName = b.Name })
                .ToListAsync();

            return View(updatedService);
        }

        [HttpGet]
        public async Task<IActionResult> ViewDetails(int id)
        {
            var service = await _context.Services
                .Include(s => s.Provider)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (service == null)
            {
                return NotFound();
            }

            var ServicePrice = (decimal)service.OriginalPrice;
            var model = new ServiceViewModel
            {
                ServiceId = service.Id,
                ServiceName = service.ServiceName,
                Category = service.Category,
                Description = service.Description,
                Price = ServicePrice,
                SelectedBrands = service.Brands, // Assuming Brands is a list of IDs or names
                
            };
            var brands = await _context.Brands
                               .Where(b => model.SelectedBrands.Contains(b.Id))
                               .ToListAsync();
            Console.WriteLine($"Number of Brands found: {brands.Count}");
            ViewBag.Provider = service.Provider?.BusinessName;
            ViewBag.Brands = brands;
            return View(model);
        }

        

    }
}
