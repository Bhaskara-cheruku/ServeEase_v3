using Microsoft.AspNetCore.Mvc;
using ServeEase_v3.Data;
using ServeEase_v3.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using ServeEase_v3.Services;

namespace ServeEase_v3.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("Admin")]
    public class AdminController : Controller
    {
        private readonly UserProfileService _profileService;
        private readonly ApplicationDbContext _context;
        private readonly EmailSender _emailSender;

        public AdminController(ApplicationDbContext context, EmailSender email, UserProfileService profileService)
        {
            _context = context;
            _emailSender = email;
            _profileService = profileService;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _profileService.GetUserAsync(User);

            return View(user);
        }

        [HttpGet("ManageProviders")]
        public async Task<IActionResult> ManageProviders()
        {
            var pendingProviders = await _context.Providers
                .Include(p => p.User) 
                .Where(p => !p.IsApproved)
                .ToListAsync();

            return View(pendingProviders);
        }

        [HttpPost("ApproveProvider")]
        public async Task<IActionResult> ApproveProvider(int providerId)
        {
            var provider = await _context.Providers.FindAsync(providerId);
            if (provider == null)
                return NotFound();

            provider.IsApproved = true;
            await _context.SaveChangesAsync();

            return RedirectToAction("ManageProviders");
        }

        [HttpPost("RejectProvider")]
        public async Task<IActionResult> RejectProvider(RejectProviderViewModel model)
        {
            if (ModelState.IsValid)
            {
                var provider = await _context.Providers.FindAsync(model.ProviderId);
                if (provider == null)
                {
                    return NotFound();
                }

                var user = await _context.Users.FindAsync(provider.UserId);
                if (user == null)
                {
                    return NotFound();
                }

                // Send the rejection email
                string subject = "Your Provider Application Has Been Rejected";
                string message = $"Dear {user.UserName},\n\nWe regret to inform you that your provider application has been rejected for the following reason:\n\n{model.Reason}\n\nThank you for your understanding.\n\nRegards,\nServeEase Team";

                await _emailSender.SendEmailAsync(user.Email, subject, message);
                // Optionally, remove or mark the provider as rejected in the database
                //_context.Providers.Remove(provider); // Or set a "Rejected" status
                //await _context.SaveChangesAsync();
                TempData["Message"] = "The rejection email has been sent successfully.";
                return RedirectToAction("ManageProviders");
            }
            else
            {
                return RedirectToAction("ManageProviders");

            }
        }

        [HttpGet("ViewUsersAndProviders")]
        public async Task<IActionResult> ViewUsersAndProviders()
        {
            var users = await _context.Users.ToListAsync();
            var providers = await _context.Providers
                .Include(p => p.User)
                .ToListAsync();

            var model = new AdminDashboardViewModel
            {
                Users = users,
                Providers = providers
            };

            return View(model);
        }
        [HttpGet("ViewServices")]
        public async Task<IActionResult> ViewServices()
        {
            var services = await _context.Services
                .Include(s => s.Provider)
                .ThenInclude(p => p.User)
                .Where(s => s.Provider.IsApproved)
                .ToListAsync();

            var model = services.Select(s => new ServiceAdminViewModel
            {
                Id=s.Id,
                ServiceName = s.ServiceName,
                Price = s.Price,
                ProviderName = s.Provider.User.UserName,
                BusinessName = s.Provider.BusinessName,
                OriginalPrice=s.OriginalPrice
                
            }).ToList();

            return View(model);
        }
      
        [HttpPost]
        public async Task<IActionResult> UpdatePrice(int serviceId, string actionType, decimal adjustmentValue)
        {
            var service = await _context.Services.FindAsync(serviceId);
            if (service == null)
            {
                return NotFound();
            }

            if (actionType == "addPrice")
            {
                service.Price += adjustmentValue; 
            }
            else if (actionType == "addDiscount")
            {
                // Optionally you can add logic to apply a discount
                if (service.OriginalPrice.HasValue && service.OriginalPrice > 0)
                {
                    service.Price -= (service.Price * adjustmentValue)/100; // Apply the discount
                }
                
            }

            // Update the service price
            await _context.SaveChangesAsync();

            return RedirectToAction("ViewServices"); // Redirect after update
        }

        [HttpPost("filter")]
        public async Task<IActionResult> filter(string searchTerm)
        {
            var usersQuery = _context.Users.AsQueryable();
            var providersQuery = _context.Providers.Include(p => p.User).AsQueryable();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();

                // Filter users and providers by ID, Email, or Name
                usersQuery = usersQuery.Where(u => u.Id.ToString().Contains(searchTerm) ||
                                                   u.Email.ToLower().Contains(searchTerm) ||
                                                   u.PhoneNumber.Contains(searchTerm));

                providersQuery = providersQuery.Where(p => p.Id.ToString().Contains(searchTerm) ||
                                                           p.BusinessName.ToLower().Contains(searchTerm) ||
                                                           p.User.Email.ToLower().Contains(searchTerm));
            }

            var model = new CustomersViewModel
            {
                Users = await usersQuery.ToListAsync(),
                Providers = await providersQuery.ToListAsync()
            };

           
            ViewData["SearchTerm"] = searchTerm;

            return View("ViewUsersAndProviders", model);
        }
        [HttpPost]
        [Route("admin/ToggleUserBlockStatus")]
        public async Task<IActionResult> ToggleUserBlockStatus(string userId, string reason)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user != null)
            {
                user.IsBlocked = !user.IsBlocked;
                await _context.SaveChangesAsync();
            }
            string subject = "Your ServeEase Account Was Blocked";
            string message = $"Dear {user.UserName},\n\nWe regret to inform you that your Account has been Blocked for the following reason:\n\n{reason}\n\nThank you for your understanding.\n\nRegards,\nServeEase Team";

            await _emailSender.SendEmailAsync(user.Email, subject, message);
            return RedirectToAction("ViewUsersAndProviders");
        }

        [HttpPost]
        [Route("admin/toggle-provider-block-status")]
        public async Task<IActionResult> ToggleProviderBlockStatus(int providerId)
        {
            var provider = await _context.Providers.FindAsync(providerId);
            if (provider != null)
            {
                provider.User.IsBlocked = !provider.User.IsBlocked;
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }

    }
}
