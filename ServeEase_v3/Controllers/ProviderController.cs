using System.Data;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.CodeAnalysis.Host.Mef;
using ServeEase_v3.Models;

namespace ServeEase_v3.Controllers
{
    [Authorize(Roles = "Provider")]
    public class ProviderController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IProviderService _providerService;

        public ProviderController(ApplicationDbContext context, IProviderService providerService)
        {
            _context = context;
            _providerService = providerService;
        }

        //[HttpGet]
        //public IActionResult ProviderRegistration(string userId)
        //{
        //    var model = new ProviderViewModel
        //    {
        //        UserId = userId
        //    };
        //    return View(model);
        //}

        //[HttpPost]
        //public async Task<IActionResult> ProviderRegistration(ProviderViewModel model)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        var provider = new Provider
        //        {
        //            UserId = model.UserId,
        //            BusinessName = model.BusinessName,
        //            IsApproved = false 
        //        };

        //        _context.Add(provider);
        //        await _context.SaveChangesAsync();

        //        return RedirectToAction("AddServices", new { providerId = provider.Id });
        //    }
        //    return View(model);
        //}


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
        //[HttpGet]
        //public IActionResult AddServices(int providerId)
        //{
        //    var brands = _context.Brands
        //.Select(b => new BrandViewModel
        //{
        //    BrandId = b.Id,
        //    BrandName = b.Name
        //}).ToList();

        //    var model = new ServiceViewModel
        //    {

        //        ProviderId = providerId,
        //        Brands = brands 
        //    };

        //    return View(model);
        //}

        //[HttpPost]
        //public async Task<IActionResult> AddServices(ServiceViewModel model)
        //{

        //    if (ModelState.IsValid)
        //    {
        //        if (model.Image == null)
        //        {
        //            ModelState.AddModelError("Image", "Please upload an image.");
        //            return View(model); // Optionally, return the view with the model to display the error message
        //        }

        //        byte[] imageBytes = null;

        //        using (var memoryStream = new MemoryStream())
        //        {
        //            await model.Image.CopyToAsync(memoryStream);
        //            imageBytes = memoryStream.ToArray();
        //        }

        //        var service = new Service
        //        {
        //            ServiceName = model.ServiceName,
        //            Price = model.Price,
        //            Category=model.Category,
        //            Description=model.Description,
        //            ProviderId = model.ProviderId,
        //            OriginalPrice=model.Price,
        //            Image=imageBytes,
        //            Brands=model.SelectedBrands
        //        };
        //        if (model.Image != null)

        //        _context.Add(service);
        //        await _context.SaveChangesAsync();

        //        return RedirectToAction("ProviderDashboard", new { providerId = model.ProviderId });
        //    }
        //    return Ok(ModelState);
        //}
        //[HttpGet("Service/GetServiceImage/{serviceName}")]
        //public async Task<IActionResult> GetServiceImage(string serviceName)
        //{
        //    var service = await _context.Services
        //        .FirstOrDefaultAsync(s => s.ServiceName == serviceName);

        //    if (service?.Image != null)
        //    {
        //        return File(service.Image, "image/jpeg");
        //    }

        //    return NotFound();
        //}

        [HttpGet]
        public async Task<IActionResult> AddServices(int providerId)
        {
            var model = await _providerService.GetServiceViewModelAsync(providerId);
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> AddServices(ServiceViewModel model)
        {
            if (ModelState.IsValid)
            {
                
                await _providerService.AddServiceAsync(model);
                return RedirectToAction("ProviderDashboard", new { providerId = model.ProviderId });
            }

            return Ok(ModelState);
        }

        [HttpGet("Service/GetServiceImage/{serviceName}")]
        public async Task<IActionResult> GetServiceImage(string serviceName)
        {
            var image = await _providerService.GetServiceImageAsync(serviceName);
            if (image != null)
            {
                return File(image, "image/jpeg");
            }

            return NotFound();
        }

        //[Route("Provider/ProviderDashboard/{providerId}")]
        //public IActionResult ProviderDashboard(int providerId)
        //{

        //    var provider = _context.Providers
        //        .Include(p => p.Services) 
        //        .FirstOrDefault(p => p.Id == providerId);

        //    if (provider == null)
        //    {
        //        return NotFound(); 
        //    }

        //    var user = _context.Users.FirstOrDefault(u => u.Id == provider.UserId);

        //    if (user == null)
        //    {
        //        return NotFound(); 
        //    }
        //    var model = new ProviderDashboardViewModel
        //    {
        //        ProviderId = provider.Id,
        //        UserId=user.Id,
        //        BusinessName = provider.BusinessName,
        //        Username = user.UserName,
        //        Email = user.Email,
        //        PhoneNumber = user.PhoneNumber,
        //        Address = $"{user.Street}, {user.City}, {user.State}, {user.PostalCode}", 
        //        IsApproved = provider.IsApproved,
        //        Services = provider.Services?.Select(s => new ServiceViewModel
        //        {
        //            ServiceId = s.Id,
        //            ServiceName = s.ServiceName,
        //            Price = s.Price
        //        }).ToList() ?? new List<ServiceViewModel>()
        //    };

        //    return View(model);
        //}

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
        //public IActionResult ManageServices(int ProviderId)
        //{

        //    var services = _context.Services.Where(s => s.ProviderId == ProviderId).ToList();

        //    ViewBag.ProviderId = ProviderId;

        //    return View(services);
        //}

        public async Task<IActionResult> ManageServices(int providerId)
        {
            
            var services = await _providerService.GetServicesByProviderIdAsync(providerId);

            ViewBag.ProviderId = providerId;

            return View(services);
        }









        public async Task<IActionResult> DeleteService(int id)
        {
            //var service = await _context.Services
            //                     .Include(s => s.Bookings)
            //                     .FirstOrDefaultAsync(s => s.Id == id);
            // if (service == null)
            // {
            //     return NotFound();
            // }
            // var hasConfirmedBookings = service.Bookings.Any(b => b.Status == BookingStatus.confirmed);

            // if (hasConfirmedBookings)
            // {
            //     // If there are confirmed bookings, prevent deletion and show a message

            //     ModelState.AddModelError(string.Empty,"You cannot delete this service because you have pending bookings that need to be completed.");

            //     return RedirectToAction("ManageServices", new { providerId = service.ProviderId });
            // }
            // _context.Services.Remove(service);
            // await _context.SaveChangesAsync();
            // return RedirectToAction("ManageServices", new { providerId = service.ProviderId });

            var result = await _providerService.DeleteServiceAsync(id);

            if (!result.Success)
            {
                // If deletion failed, add the error to the model state and redirect to manage services
                ModelState.AddModelError(string.Empty, result.ErrorMessage);
                return RedirectToAction("ManageServices", new { providerId = result.ProviderId }); // Assuming providerId is available in the context
            }

            // If deletion succeeded, redirect to manage services
            return RedirectToAction("ManageServices", new { providerId = result.ProviderId });

        }





        //[HttpGet]
        //public async Task<IActionResult> EditService(int id)
        //{
        //    var service = await _context.Services.FirstOrDefaultAsync(s => s.Id == id);
        //    if (service == null)
        //    {
        //        return NotFound();
        //    }
        //    var Brands = await _context.Brands.ToListAsync();
        //    List<BrandViewModel> existedBrands = new List<BrandViewModel>();
        //    foreach (var brands in Brands)
        //    {
        //        existedBrands.Add ( new BrandViewModel
        //        {
        //            BrandId = brands.Id,
        //            BrandName = brands.Name
        //        });
        //       }
        //    // Map service data to ViewModel
        //    var viewModel = new ServiceViewModel
        //    {
        //        ServiceId = service.Id,
        //        ProviderId = service.ProviderId,
        //        ServiceName = service.ServiceName,
        //        Category = service.Category,
        //        Description = service.Description,
        //        Price = service.Price,
        //        Brands = existedBrands,
        //        SelectedBrands = service.Brands 
        //    };

        //    return View(viewModel);
        //}
        //[HttpPost]
        //public async Task<IActionResult> EditService(ServiceViewModel updatedService)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        var service = await _context.Services.FirstOrDefaultAsync(s => s.Id == updatedService.ServiceId);
        //        if (service == null)
        //        {
        //            return NotFound();
        //        }

        //        // Update service properties
        //        service.ServiceName = updatedService.ServiceName;
        //        service.Category = updatedService.Category;
        //        service.Description = updatedService.Description;
        //        service.Price = updatedService.Price;

        //        // Update selected brands
        //        service.Brands = updatedService.SelectedBrands;

        //        // Handle image upload
        //        if (updatedService.Image != null)
        //        {
        //            using var memoryStream = new MemoryStream();
        //            await updatedService.Image.CopyToAsync(memoryStream);
        //            service.Image = memoryStream.ToArray();
        //        }

        //        _context.Services.Update(service);
        //        await _context.SaveChangesAsync();

        //        return RedirectToAction("ManageServices", new { providerId = updatedService.ProviderId });
        //    }

        //    // Reload brands for the dropdown in case of validation errors
        //    updatedService.Brands = await _context.Brands
        //        .Select(b => new BrandViewModel { BrandId = b.Id, BrandName = b.Name })
        //        .ToListAsync();

        //    return View(updatedService);
        //}

        // GET: Provider/UpdateService/5

        [HttpGet]
        public async Task<IActionResult> UpdateService(int ProviderId,int ServiceId)
        {

            var service = await _providerService.GetServiceByIdAsync(ProviderId, ServiceId);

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

            var (success, errorMessage) = await _providerService.UpdateServiceAsync(updatedService);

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
        //public async Task<IActionResult> ViewDetails(int id)
        //{
        //    var service = await _context.Services
        //        .Include(s => s.Provider)
        //        .FirstOrDefaultAsync(s => s.Id == id);
        //    var reviews =  await _context.reviews.Where(r => r.ServiceId == id).ToListAsync();
        //    if (service == null)
        //    {
        //        return NotFound();
        //    }
        //    var ServicePrice = (decimal)service.OriginalPrice;
        //    var model = new ServiceViewModel
        //    {
        //        ServiceId = service.Id,
        //        ServiceName = service.ServiceName,
        //        Category = service.Category,
        //        Description = service.Description,
        //        Price = ServicePrice,
        //        SelectedBrands = service.Brands,
        //        Reviews = reviews,
        //    };
        //    var brands = await _context.Brands
        //                       .Where(b => model.SelectedBrands.Contains(b.Id))
        //                       .ToListAsync();
        //    ViewBag.Provider = service.Provider?.BusinessName;
        //    ViewBag.Brands = brands;
        //    return View(model);
        //}

        public async Task<IActionResult> ViewDetails(int providerId,int serviceId)
        {
            ServiceViewModel model = await _providerService.GetServiceByIdAsync(providerId, serviceId);
            return View(model);
        }





        //[HttpGet]
        //public IActionResult ManageAvailability(int providerId)
        //{
        //    var existingAvailabilities = _context.Availabilities
        //        .Where(a => a.ProviderId == providerId)
        //        .ToList();

        //    var model = new ProviderAvailabilityViewModel
        //    {
        //        ProviderId = providerId,
        //        ExistingAvailabilities = existingAvailabilities
        //    };

        //    return View(model);
        //}
        //[HttpPost]
        //public async Task<IActionResult> ManageAvailability(ProviderAvailabilityViewModel model, string availableDates)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        foreach (DateTime date in model.AvailableDates) {
        //            if (date <= DateTime.Now)
        //            {
        //                ModelState.AddModelError(string.Empty, "Date should be in future");
        //                return View(model);
        //            }
        //        }

        //        if (!string.IsNullOrEmpty(availableDates))
        //        {
        //            model.AvailableDates = availableDates.Split(',')
        //                .Select(date => DateTime.ParseExact(date.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture))
        //                .ToList();
        //            model.AvailableDates = availableDates.Split(',')
        //            .Select(date =>
        //            {
        //                DateTime parsedDate;
        //                return DateTime.TryParseExact(date.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out parsedDate)
        //                ? parsedDate
        //        : (DateTime?)null;
        //            })
        //            .Where(d => d.HasValue)
        //            .Select(d => d.Value)
        //            .ToList();
        //        }

        //        if (model.AvailableDates != null && model.AvailableDates.Any())
        //        {
        //            foreach (var date in model.AvailableDates)
        //            {
        //                var existingAvailability = _context.Availabilities
        //                    .FirstOrDefault(a => a.ProviderId == model.ProviderId && a.AvailableDate.Date == date.Date);

        //                if (existingAvailability == null)
        //                {
        //                    var availability = new Availability
        //                    {
        //                        ProviderId = model.ProviderId,
        //                        AvailableDate = date,
        //                        MaxBookings = model.MaxBookings
        //                    };
        //                    _context.Availabilities.Add(availability);
        //                }
        //                else
        //                {
        //                    existingAvailability.MaxBookings = model.MaxBookings;
        //                }
        //            }

        //            await _context.SaveChangesAsync();
        //            return RedirectToAction("ManageAvailability", new { providerId = model.ProviderId });
        //        }
        //        else
        //        {

        //            ModelState.AddModelError(string.Empty, "Please select the future date and please make ensure that Max Bookings per Day should greater that 1");

        //            return RedirectToAction("ManageAvailability", new { providerId = model.ProviderId });
        //        }

        //    }

        //    ModelState.AddModelError("", "Please select at least one available date.");
        //    model.ExistingAvailabilities = _context.Availabilities
        //        .Where(a => a.ProviderId == model.ProviderId)
        //        .ToList();
        //    return View(model);
        //}

        //[HttpPost]
        //public async Task<IActionResult> DeleteAvailability(int id)
        //{
        //    var availability = _context.Availabilities.Find(id);
        //    if (availability != null)
        //    {
        //        _context.Availabilities.Remove(availability);
        //        await _context.SaveChangesAsync();
        //    }
        //    return RedirectToAction("ManageAvailability", new { providerId = availability.ProviderId });
        //}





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



        //public async Task<IActionResult> ProviderBookings(int providerId)
        //{
        //    var bookings = await _context.Bookings
        //        .Include(b => b.Service)
        //        .Where(b => b.Service.ProviderId == providerId)
        //        .ToListAsync();

        //    return View(bookings);
        //}


        //[HttpGet]
        //public IActionResult TodayBookings(int providerId)
        //{
        //    var today = DateTime.Today;

        //    // Fetch bookings for the provider's services
        //    var bookings = _context.Bookings
        //        .Include(b => b.Service)
        //        .Where(b => b.Service.ProviderId == providerId && b.BookingDate.Date == today)
        //        .Select(b => new ProviderBookingsViewModel
        //        {
        //            BookingId = b.Id,
        //            ServiceName = b.Service.ServiceName,
        //            CustomerName = b.user.UserName,
        //            CustomerContact = b.user.PhoneNumber,
        //            BookingDate = b.BookingDate
        //        }).ToList();

        //    ViewBag.ProviderId = providerId;
        //    return View(bookings);
        //}
        //[HttpGet]
        //public IActionResult BookingHistory(int providerId)
        //{
        //    var today = DateTime.Today;

        //    // Fetch past bookings for the provider's services
        //    var bookings = _context.Bookings
        //        .Include(b => b.Service)
        //        .Where(b => b.Service.ProviderId == providerId && b.BookingDate.Date < today)
        //        .Select(b => new ProviderBookingsViewModel
        //        {
        //            BookingId = b.Id,
        //            ServiceName = b.Service.ServiceName,
        //            CustomerName = b.user.UserName,
        //            CustomerContact = b.user.PhoneNumber,
        //            BookingDate = b.BookingDate

        //        }).ToList();

        //    ViewBag.ProviderId = providerId;
        //    return View(bookings);
        //}


        [HttpGet]
        public IActionResult TodayBookings(int providerId)
        {
            var bookings = _providerService.GetTodayBookings(providerId);
            ViewBag.ProviderId = providerId;
            return View(bookings);
        }

        [HttpGet]
        public IActionResult BookingHistory(int providerId)
        {
            var bookings = _providerService.GetBookingHistory(providerId);
            ViewBag.ProviderId = providerId;
            return View(bookings);
        }

    }
}
