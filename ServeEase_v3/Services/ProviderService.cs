using ServeEase_v3.Models;

namespace ServeEase_v3.Services
{
    public class ProviderService : IProviderService
    {
        private readonly IProviderRepository _providerRepository;
        private readonly UserProfileService _userProfileService;
        public ProviderService(IProviderRepository providerRepository, UserProfileService userProfileService)
        {
            _providerRepository = providerRepository;
            _userProfileService = userProfileService;
        }

        public async Task<int> RegisterProviderAsync(ProviderViewModel model)
        {
            var provider = new Provider
            {
                UserId = model.UserId,
                BusinessName = model.BusinessName,
                IsApproved = false
            };

            await _providerRepository.AddProviderAsync(provider);
            return provider.Id;
        }
        public async Task<ServiceViewModel> GetServiceViewModelAsync(int providerId)
        {
            var brands = await _providerRepository.GetAllBrandsAsync();

            return new ServiceViewModel
            {
                ProviderId = providerId,
                Brands = brands
            };
        }

        public async Task AddServiceAsync(ServiceViewModel model)
        {
            byte[] imageBytes = null;

            if (model.Image != null)
            {
                using (var memoryStream = new MemoryStream())
                {
                    await model.Image.CopyToAsync(memoryStream);
                    imageBytes = memoryStream.ToArray();
                }
            }

            var service = new Service
            {
                ServiceName = model.ServiceName,
                Price = model.Price,
                Category = model.Category,
                Description = model.Description,
                ProviderId = model.ProviderId,
                OriginalPrice = model.Price,
                Image = imageBytes,
                Brands = model.SelectedBrands
            };

            await _providerRepository.AddServiceAsync(service);
        }

        public async Task<byte[]> GetServiceImageAsync(string serviceName)
        {
            var service = await _providerRepository.GetServiceByNameAsync(serviceName);
            return service?.Image;
        }

        public async Task<ProviderDashboardViewModel> GetProviderDashboardAsync(int providerId)
        {
            var provider = await _providerRepository.GetProviderWithServicesAsync(providerId);
            if (provider == null) return null;

            var user = await _userProfileService.GetUserByIdAsync(provider.UserId);
            if (user == null) return null;

            return new ProviderDashboardViewModel
            {
                ProviderId = provider.Id,
                UserId = user.Id,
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
        }

        public async Task<ICollection<Service>> GetServicesByProviderIdAsync(int providerId)
        {
            var provider = await _providerRepository.GetProviderWithServicesAsync(providerId);

            ICollection<Service> services = provider.Services;

            return services;
        }

        public async Task<(bool Success, string ErrorMessage, int ProviderId)> DeleteServiceAsync(int serviceId)
        {
            
            var service = await _providerRepository.GetServiceWithBookingsAsync(serviceId);

            if (service == null)
            {
                return (false, "Service not found.",service.Provider.Id);
            }

            if (_providerRepository.HasConfirmedBookings(service))
            {
                return (false, "You cannot delete this service because there are pending bookings that need to be completed.", service.Provider.Id);
            }

            _providerRepository.RemoveService(service);

            return (true, string.Empty, service.Provider.Id);
        }

        public async Task<ServiceViewModel> GetServiceByIdAsync(int ProviderId,int ServiceId)
        {
            var provider = await _providerRepository.GetProviderWithServicesAsync(ProviderId);
            if (provider == null)
            {
                return null;
            }
            var existedservice = provider.Services.FirstOrDefault(s => s.Id == ServiceId);
            if (existedservice == null) 
            {
                return null;
            }
            var reviews = await _providerRepository.GetReviewsByServiceIdAsync(existedservice.Id);
            var existedBrands = await _providerRepository.GetBrandsByIdsAsync(existedservice.Brands);
            
            List<BrandViewModel> Brands = new List<BrandViewModel>();
            foreach (var brands in existedBrands)
            {
                Brands.Add(new BrandViewModel
                {
                    BrandId = brands.Id,
                    BrandName = brands.Name,
                });
            }
            var viewModel = new ServiceViewModel
            {
                ServiceId = existedservice.Id,
                ProviderId = existedservice.ProviderId,
                ServiceName = existedservice.ServiceName,
                Category = existedservice.Category,
                Description = existedservice.Description,
                Price = existedservice.Price,
                Brands = Brands,
                SelectedBrands = existedservice.Brands,
                Reviews = reviews
                
            };
            return viewModel;
        }


        public async Task<(bool Success, string ErrorMessage)> UpdateServiceAsync(ServiceViewModel updatedService)
        {
            // Fetch the provider from cache first
            var provider = await _providerRepository.GetProviderWithServicesAsync(updatedService.ProviderId);
            if (provider == null)
            {
                return (false, "Provider not found.");
            }

            // Find the service that needs to be updated from the cached provider's services
            var service = provider.Services.FirstOrDefault(s => s.Id == updatedService.ServiceId);
            if (service == null)
            {
                return (false, "Service not found.");
            }

            // Update service properties
            service.ServiceName = updatedService.ServiceName;
            service.Category = updatedService.Category;
            service.Description = updatedService.Description;
            service.Price = updatedService.Price;

            // Update selected brands
            service.Brands = updatedService.SelectedBrands;

            // Handle image upload if provided
            if (updatedService.Image != null)
            {
                using var memoryStream = new MemoryStream();
                await updatedService.Image.CopyToAsync(memoryStream);
                service.Image = memoryStream.ToArray();
            }

            // Update service in the database
            await _providerRepository.UpdateServiceAsync(service);

            // Invalidate cache for the provider (since services are updated)
            await _providerRepository.RemoveProviderFromCacheAsync(provider.Id);

            // Optionally, refresh the cache to get the updated provider with services
            await _providerRepository.GetProviderWithServicesAsync(provider.Id);

            return (true, string.Empty);
        }

        public List<Availability> GetExistingAvailabilities(int providerId)
        {
            return _providerRepository.GetAvailabilitiesByProviderId(providerId);
        }

        public async Task ManageAvailabilityAsync(ProviderAvailabilityViewModel model, string availableDates)
        {
            if (!string.IsNullOrEmpty(availableDates))
            {
                model.AvailableDates = availableDates.Split(',')
                    .Select(date =>
                    {
                        DateTime parsedDate;
                        return DateTime.TryParseExact(date.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out parsedDate)
                            ? parsedDate
                            : (DateTime?)null;
                    })
                    .Where(d => d.HasValue)
                    .Select(d => d.Value)
                    .ToList();
            }

            foreach (var date in model.AvailableDates)
            {
                if (date <= DateTime.Now)
                {
                    throw new Exception("Date should be in the future.");
                }

                var existingAvailability = await _providerRepository.GetAvailabilityAsync(model.ProviderId, date);
                if (existingAvailability == null)
                {
                    var availability = new Availability
                    {
                        ProviderId = model.ProviderId,
                        AvailableDate = date,
                        MaxBookings = model.MaxBookings
                    };
                    await _providerRepository.AddAvailabilityAsync(availability);
                }
                else
                {
                    existingAvailability.MaxBookings = model.MaxBookings;
                    await _providerRepository.UpdateAvailabilityAsync(existingAvailability);
                }
            }

        }

        public async Task DeleteAvailabilityAsync(int id)
        {
            await _providerRepository.DeleteAvailabilityAsync(id);
        }

        public List<ProviderBookingsViewModel> GetTodayBookings(int providerId)
        {
            return _providerRepository.GetTodayBookings(providerId);
        }

        public List<ProviderBookingsViewModel> GetBookingHistory(int providerId)
        {
            return _providerRepository.GetBookingHistory(providerId);
        }
    }
}
