
namespace ServeEase_v3.Controllers
{
    [Authorize(Roles = "Provider")]
    public class ProviderController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IProviderService _providerService;
        private readonly UserProfileService _profileService;
        private readonly IBookingService _bookingService;
        private readonly IServiceManagementService _serviceManagementService;
        public ProviderController(ApplicationDbContext context, IProviderService providerService,UserProfileService profileService,IBookingService bookingservice,IServiceManagementService serviceManagementService)
        {
            _context = context;
            _providerService = providerService;
            _profileService = profileService;
            _bookingService = bookingservice;
            _serviceManagementService = serviceManagementService;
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
                int providerId = await _providerService.RegisterProviderAsync(model);
                return RedirectToAction("AddServices", new { providerId });
            }

            return View(model);
        }
        

        [HttpGet]
        public async Task<IActionResult> AddServices(int providerId)
        {
            var model = await _serviceManagementService.GetServiceViewModelAsync(providerId);
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> AddServices(ServiceViewModel model)
        {
            if (ModelState.IsValid)
            {
                
                await _serviceManagementService.AddServiceAsync(model);
                return RedirectToAction("ProviderDashboard", new { providerId = model.ProviderId });
            }

            return Ok(ModelState);
        }


        [HttpGet]
        public IActionResult Test()
        {
            return Content("Test Route Hit");
        }

        [Route("Provider/ProviderDashboard/{providerId}")]
        public async Task<IActionResult> ProviderDashboard(int providerId)
        {
            var model = await _providerService.GetProviderDashboardAsync(providerId);
            if (model == null)
            {
                return NotFound();
            }
            return View(model);
        }
        [HttpPost]
        public IActionResult SaveBrands(List<int> selectedBrands)
        {
            return RedirectToAction("AddServices"); 
        }
        

        public async Task<IActionResult> ManageServices(int providerId)
        {
            
            var services = await _serviceManagementService.GetServicesByProviderIdAsync(providerId);

            ViewBag.ProviderId = providerId;

            return View(services);
        }


        public async Task<IActionResult> DeleteService(int id)
        {
            

            var result = await _serviceManagementService.DeleteServiceAsync(id);

            if (!result.Success)
            {
                ModelState.AddModelError(string.Empty, result.ErrorMessage);
                return RedirectToAction("ManageServices", new { providerId = result.ProviderId }); 
            }
            ModelState.AddModelError(string.Empty, "Deleted Successfully");
            return RedirectToAction("ManageServices", new { providerId = result.ProviderId });

        }


        

        [HttpGet]
        public async Task<IActionResult> UpdateService(int ProviderId,int ServiceId)
        {

            var service = await _serviceManagementService.GetServiceByIdAsync(ProviderId, ServiceId);

            return View("EditService",service); 
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateService([FromForm] ServiceViewModel updatedService)
        {
            if (updatedService == null)
            {
                return BadRequest("Service data is required.");
            }

            var (success, errorMessage) = await _serviceManagementService.UpdateServiceAsync(updatedService);

            if (success)
            {
               
                return RedirectToAction("ManageServices", new { providerId = updatedService.ProviderId });
            }
            else
            {
                return NotFound(new { message = errorMessage });
            }
        }



        [HttpGet]
        

        public async Task<IActionResult> ViewDetails(int providerId,int serviceId)
        {
            ServiceViewModel model = await _serviceManagementService.GetServiceByIdAsync(providerId, serviceId);
            return View(model);
        }

        

        public async Task<IActionResult> EditDetails(string UserId)
        {
            User user =await  _profileService.GetUserByIdAsync(UserId);
            return PartialView("_EditFormPartial", user);
        }

        [HttpGet]
        public IActionResult ManageAvailability(int providerId)
        {
            var existingAvailabilities = _providerService.GetExistingAvailabilities(providerId);

            var model = new ProviderAvailabilityViewModel
            {
                ProviderId = providerId,
                ExistingAvailabilities = existingAvailabilities
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> ManageAvailability(ProviderAvailabilityViewModel model, string availableDates)
        {
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError("", "Please select at least one available date.");
                model.ExistingAvailabilities = _providerService.GetExistingAvailabilities(model.ProviderId);
                return View(model);
            }

            try
            {
                await _providerService.ManageAvailabilityAsync(model, availableDates);
                return RedirectToAction("ManageAvailability", new { providerId = model.ProviderId });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                model.ExistingAvailabilities = _providerService.GetExistingAvailabilities(model.ProviderId);
                return View(model);
            }
        }

        [HttpPost]
        public async Task<IActionResult> DeleteAvailability(int id,int providerId)
        {
            await _providerService.DeleteAvailabilityAsync(id);
            return RedirectToAction("ManageAvailability", new { providerId = providerId });
        }





        [HttpGet]
        public IActionResult TodayBookings(int providerId)
        {
            var bookings = _providerService.GetTodayBookings(providerId);
            
            ViewData["ProviderID"] = providerId;
            return View(bookings);
        }

        [HttpGet]
        public IActionResult BookingHistory(int providerId)
        {
            var bookings = _providerService.GetBookingHistory(providerId);
            ViewBag.ProviderId = providerId;
            return View(bookings);
        }



        [HttpPost]
        public async Task<IActionResult> StartService(int bookingId, string customerEmail, int providerId)
        {
            await _bookingService.GenerateAndSendOtpAsync(bookingId, customerEmail);
            TempData["BookingId"] = bookingId;
            return RedirectToAction("EnterOtp", new { bookingId, actionType = "Start",providerId = providerId});
        }

        [HttpGet]
        public IActionResult EnterOtp(int bookingId, string actionType,int providerId)
        {
            ViewBag.ActionType = actionType;
            ViewData["ProviderID"] = providerId;
            return View("EnterOtp", bookingId);
        }

        [HttpPost]
        public async Task<IActionResult> VerifyOtp(int bookingId, string enteredOtp, string actionType,int ProviderId)
        {
            bool isVerified = await _bookingService.VerifyOtp(bookingId, enteredOtp);
    
            if (isVerified)
            {
                if (actionType == "Start")
                {
                    TempData["SuccessMessage"] = "Service started successfully!";
                    return RedirectToAction("TodayBookings", new { providerId = ProviderId, Isstarted = true });
                }
                else if (actionType == "End")
                {
                    await _bookingService.EndService(bookingId);
                    TempData["SuccessMessage"] = "Service completed successfully!";
                    return RedirectToAction("TodayBookings", new { providerId = ProviderId });
                }
            }

            TempData["ErrorMessage"] = "Invalid OTP!";
            return RedirectToAction("EnterOtp", new { bookingId, actionType });
        }

        [HttpPost]
        public async Task<IActionResult> EndService(int bookingId, string customerEmail,int ProviderId)
        {
            await _bookingService.GenerateAndSendOtpAsync(bookingId, customerEmail);
            TempData["BookingId"] = bookingId;
            return RedirectToAction("EnterOtp", new { bookingId, actionType = "End", providerId = ProviderId });
        }



    }
}
