using Microsoft.AspNetCore.SignalR;
using Microsoft.Identity.Client;
using ServeEase_v3.Models;
using ServeEase_v3.SignalRHub;

namespace ServeEase_v3.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("Admin")]
    public class AdminController : Controller
    {
        private readonly UserProfileService _profileService;
        private readonly ApplicationDbContext _context;
        private readonly EmailSender _emailSender;
        private readonly IAdminService _adminService;
        private readonly IHubContext<DashboardHub> _hubContext;
        public AdminController(ApplicationDbContext context, EmailSender email, UserProfileService profileService, IAdminService adminService, IHubContext<DashboardHub> hubContext)
        {
            _context = context;
            _emailSender = email;
            _profileService = profileService;
            _adminService = adminService;
            _hubContext = hubContext;
        }
        [Route("Index")]
        public async Task<IActionResult> Index()
        {
            var user = await _profileService.GetUserAsync(User);

            return View(user);
        }
        [HttpGet("ManageProviders")]
        public async Task<IActionResult> ManageProviders()
        {
            var pendingProviders = await _adminService.GetPendingProviders();
            if (pendingProviders == null)
            {
                pendingProviders = new List<Provider>();
            }
            return View(pendingProviders);
        }

        [HttpPost("ApproveProvider")]
        public async Task<IActionResult> ApproveProvider(int providerId)
        {
            
            await _adminService.ApproveProvider(providerId);

            return RedirectToAction("ManageProviders");
        }

        


        [HttpPost("RejectProvider")]
        public async Task<IActionResult> RejectProvider(RejectProviderViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Invalid data provided.";
                return RedirectToAction("ManageProviders");
            }

            try
            {
                await _adminService.RejectProviderAsync(model);
                TempData["Message"] = "The rejection email has been sent successfully.";
            }
            catch (KeyNotFoundException ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction("ManageProviders");
            }
            catch (Exception)
            {
                TempData["Error"] = "An error occurred while rejecting the provider.";
            }

            return RedirectToAction("ManageProviders");
        }


       



        [HttpGet("ViewUsersAndProviders")]
        public async Task<IActionResult> ViewUsersAndProviders()
        {
            var model = await _adminService.GetDashboardDataAsync();
            return View(model);
        }


       
        [HttpGet("ViewServices")]
        public async Task<IActionResult> ViewServices()
        {
            var model = await _adminService.GetServicesAsync();
            return View(model);
        }


       

        [HttpPost]
        public async Task<IActionResult> UpdatePrice(int serviceId, string actionType, decimal adjustmentValue)
        {
            var result = await _adminService.UpdatePriceAsync(serviceId, actionType, adjustmentValue);
            if (!result)
            {
                return NotFound(); 
            }

            return RedirectToAction("ViewServices");
        }

      


        [HttpPost("filter")]
        public async Task<IActionResult> Filter(string searchTerm)
        {
            var model = await _adminService.GetFilteredUsersAndProvidersAsync(searchTerm);
            ViewData["SearchTerm"] = searchTerm;
            return View("ViewUsersAndProviders", model);
        }





        [HttpPost]
        [Route("admin/ToggleUserBlockStatus")]
        public async Task<IActionResult> ToggleUserBlockStatus(string userId, string reason)
        {
            var result = await _adminService.ToggleUserBlockStatusAsync(userId, reason);

            if (!result)
            {
                return BadRequest("Failed to toggle user block status.");
            }

            return RedirectToAction("ViewUsersAndProviders");
        }




        [HttpPost]
        [Route("admin/toggle-provider-block-status")]
        public async Task<IActionResult> ToggleProviderBlockStatus(int providerId)
        {
            string adminEmail = User.Identity.Name; 
            bool result = await _adminService.ToggleProviderBlockStatusAsync(providerId, adminEmail);

            if (!result)
            {
                return NotFound("Provider or associated user not found.");
            }

            return RedirectToAction("ViewUsersAndProviders");
        }


        [HttpGet]
        [Route("admin/user-bookings/{userId}")]
        public async Task<IActionResult> UserBookings(string userId)
        {
            List<Booking> bookings = await _adminService.GetUserBookingsAsync(userId);

            if (bookings == null || !bookings.Any())
            {
                ViewData["Message"] = "No bookings found for this user.";
            }

            return View(bookings);
        }
        [HttpGet]
        //[Route("admin/Provider-bookings/{userId")]
        public async Task<IActionResult> ProviderBookings(string userId)
        {
            List<Service> services = await _adminService.GetProviderBookings(userId);

            if(services == null || !services.Any())
            {
                ViewData["Message"] = "No Services found for this Provider.";
            }
            return View(services);
        }








        [HttpPost("Admin/ToggleServiceStatus")]
        public async Task<IActionResult> ToggleServiceStatus(int serviceId, bool isActive, string reason)
        {
            var success = await _adminService.ToggleServiceStatusAsync(serviceId, isActive, reason);

            if (success)
            {
                TempData["SuccessMessage"] = "Service status updated successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = "Service not found.";
            }

            return RedirectToAction("ViewServices");
        }



        //[HttpPost]
        //public async Task<IActionResult> ContactAdmin(string name, string email, string message, string userId)
        //{
        //    bool result = _adminService.ContactAdmin(name, email, message,userId);

        //    TempData["SuccessMessage"] = "Your message has been sent to the admin. We will get back to you soon.";
        //    return RedirectToAction("SearchServices", "Service", new { category = (string)null, query = (string)null });
        //}
        [Route("DashBoard")]
        public async Task<IActionResult> DashBoard()
        {
            ViewBag.TotalBookings = await _adminService.GetTotalBookingsAsync();
            ViewBag.TotalRevenue = await _adminService.GetTotalRevenueAsync();
            ViewBag.TotalUsers = await _adminService.GetTotalUsersAsync();
            IEnumerable<Booking> recentBookings = await _adminService.GetRecentBookingsAsync();
            return View(recentBookings);
        }

        public async Task<IActionResult> UpdateDashboard()
        {
            await _hubContext.Clients.All.SendAsync("UpdateDashboard");
            return Ok();
        }





    }
}
