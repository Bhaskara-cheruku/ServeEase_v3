using Microsoft.AspNetCore.Mvc;
using ServeEase_v3.Data;
using ServeEase_v3.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace ServeEase_v3.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Action to view pending providers for approval
        [HttpGet("ManageProviders")]
        public async Task<IActionResult> ManageProviders()
        {
            var pendingProviders = await _context.Providers
                .Include(p => p.User) // Assuming a navigation property exists for User
                .Where(p => !p.IsApproved)
                .ToListAsync();

            return View(pendingProviders);
        }

        // Approve a provider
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

        // Reject a provider
        [HttpPost("RejectProvider")]
        public async Task<IActionResult> RejectProvider(int providerId)
        {
            var provider = await _context.Providers.FindAsync(providerId);
            if (provider == null)
                return NotFound();

            _context.Providers.Remove(provider);
            await _context.SaveChangesAsync();
            return RedirectToAction("ManageProviders");
        }

        // View all users and providers
        [HttpGet("ViewUsersAndProviders")]
        public async Task<IActionResult> ViewUsersAndProviders()
        {
            var users = await _context.Users.ToListAsync();
            var providers = await _context.Providers
                .Include(p => p.User) // Assuming a navigation property for User
                .ToListAsync();

            var model = new AdminDashboardViewModel
            {
                Users = users,
                Providers = providers
            };

            return View(model);
        }

        // View all services with provider details
        [HttpGet("ViewServices")]
        public async Task<IActionResult> ViewServices()
        {
            var services = await _context.Services
                .Include(s => s.Provider)
                .ThenInclude(p => p.User) // Assuming a navigation property for User
                .Where(s => s.Provider.IsApproved)
                .ToListAsync();

            var model = services.Select(s => new ServiceAdminViewModel
            {
                ServiceName = s.ServiceName,
                Price = s.Price,
                ProviderName = s.Provider.User.UserName, // Adjust property name for User's full name
                BusinessName = s.Provider.BusinessName
            }).ToList();

            return View(model);
        }
    }
}
