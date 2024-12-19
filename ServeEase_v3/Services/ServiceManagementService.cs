using Microsoft.Extensions.Caching.Memory;
using ServeEase_v3.Models;

namespace ServeEase_v3.Services
{
    public class ServiceManagementService:IServiceManagementService
    {
        private readonly IProviderRepository _providerRepository;
        private readonly IServiceRepository _serviceRepository;
        private readonly IBookingRepository _bookingRepository;
        private readonly IMemoryCache _cache;
        public ServiceManagementService(IProviderRepository providerRepository, IServiceRepository serviceRepository, IBookingRepository bookingRepository,IMemoryCache cache)
        {
            _providerRepository = providerRepository;
            _serviceRepository = serviceRepository;
            _bookingRepository = bookingRepository;
            _cache = cache;
        }


        public async Task<List<Service>> GetAllServicesAsync()
        {
            if (!_cache.TryGetValue("AllServices", out List<Service> cachedServices))
            {
                cachedServices = await _serviceRepository.GetAllServices();

                _cache.Set("AllServices", cachedServices, new MemoryCacheEntryOptions
                {
                    SlidingExpiration = TimeSpan.FromMinutes(10),
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30)
                });
            }

            return cachedServices;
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
                OriginalPrice = model.OriginalPrice ?? model.Price,
                Image = imageBytes,
                EstimatedDurationInHours = model.EstimatedDurationInHours,
                ServiceRadius = model.ServiceRadius,
                ExperienceDetails = model.ExperienceDetails,
                Latitude=model.Latitude,
                Longitude=model.Longitude,
                IsActive = model.IsActive
            };

            _cache.Remove("AllServices");
            await _serviceRepository.AddServiceAsync(service);
        }
        public async Task<byte[]> GetServiceImageAsync(string serviceName)
        {
            var service = await _serviceRepository.GetServiceByNameAsync(serviceName);
            return service?.Image;
        }
        public async Task<ICollection<Service>> GetServicesByProviderIdAsync(int providerId)
        {
            //Provider provider = await _providerRepository.GetProviderWithServicesAsync(providerId);

            //ICollection<Service> services = provider.Services;

            //return services;

            ICollection<Service> allservices = (await GetAllServicesAsync()).Where(s=> s.ProviderId == providerId).ToList();
            return allservices;
        }
        public async Task<(bool Success, string ErrorMessage, int ProviderId)> DeleteServiceAsync(int serviceId)
        {

            Service service = await _serviceRepository.GetServiceWithBookingsAsync(serviceId);

            if (service == null)
            {
                return (false, "Service not found.", service.Provider.Id);
            }

            if (_bookingRepository.HasConfirmedBookings(service))
            {
                return (false, "You cannot delete this service because there are pending bookings that need to be completed.", service.Provider.Id);
            }

            await _serviceRepository.RemoveService(service);

            return (true, string.Empty, service.Provider.Id);
        }

        public async Task<ServiceViewModel> GetServiceByIdAsync(int ProviderId, int ServiceId)
        {
            Provider provider = await _providerRepository.GetProviderWithServicesAsync(ProviderId);
            if (provider == null)
            {
                return null;
            }
            Service existedservice = provider.Services.FirstOrDefault(s => s.Id == ServiceId);
            if (existedservice == null)
            {
                return null;
            }
            List<Review> reviews = await _providerRepository.GetReviewsByServiceIdAsync(existedservice.Id);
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
            var provider = await _providerRepository.GetProviderWithServicesAsync(updatedService.ProviderId);
            if (provider == null)
            {
                return (false, "Provider not found.");
            }
            var service = provider.Services.FirstOrDefault(s => s.Id == updatedService.ServiceId);
            if (service == null)
            {
                return (false, "Service not found.");
            }

            service.ServiceName = updatedService.ServiceName;
            service.Category = updatedService.Category;
            service.Description = updatedService.Description;
            service.Price = updatedService.Price;

            service.Brands = updatedService.SelectedBrands;

            if (updatedService.Image != null)
            {
                using var memoryStream = new MemoryStream();
                await updatedService.Image.CopyToAsync(memoryStream);
                service.Image = memoryStream.ToArray();
            }

            await _serviceRepository.UpdateServiceAsync(service);

            await _providerRepository.RemoveProviderFromCacheAsync(provider.Id);

            await _providerRepository.GetProviderWithServicesAsync(provider.Id);

            return (true, string.Empty);
        }

    }
}
