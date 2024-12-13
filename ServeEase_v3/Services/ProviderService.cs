using Microsoft.EntityFrameworkCore;
using ServeEase_v3.Models;

namespace ServeEase_v3.Services
{
    public class ProviderService : IProviderService
    {
        private readonly IProviderRepository _providerRepository;
        private readonly UserProfileService _userProfileService;
        private readonly IServiceRepository _serviceRepository;
        private readonly IBookingRepository _bookingRepository;
        private readonly IAvailabilityRepository _availabilityRepository;
        public ProviderService(IProviderRepository providerRepository, UserProfileService userProfileService, IServiceRepository serviceRepository, IBookingRepository bookingRepository, IAvailabilityRepository availabilityRepository)
        {
            _providerRepository = providerRepository;
            _userProfileService = userProfileService;
            _serviceRepository = serviceRepository;
            _bookingRepository = bookingRepository;
            _availabilityRepository = availabilityRepository;
        }

        public async Task<int> RegisterProviderAsync(ProviderViewModel model)
        {
            var provider = new Provider
            {
                UserId = model.UserId,
                BusinessName = model.BusinessName,
                StartWorkingHour = model.StartWorkingHour,   
                EndWorkingHour = model.EndWorkingHour,
                IsApproved = false
            };
           
            await _providerRepository.AddProviderAsync(provider);
           
            return provider.Id;
        }

        //public async Task<ServiceViewModel> GetServiceViewModelAsync(int providerId)
        //{
        //    var brands = await _providerRepository.GetAllBrandsAsync();

        //    return new ServiceViewModel
        //    {
        //        ProviderId = providerId,
        //        Brands = brands
        //    };
        //}

        //public async Task AddServiceAsync(ServiceViewModel model)
        //{
        //    byte[] imageBytes = null;

        //    if (model.Image != null)
        //    {
        //        using (var memoryStream = new MemoryStream())
        //        {
                   
        //            await model.Image.CopyToAsync(memoryStream);
        //            imageBytes = memoryStream.ToArray(); 
        //        }
        //    }

        //    var service = new Service
        //    {
        //        ServiceName = model.ServiceName,
        //        Price = model.Price,
        //        Category = model.Category,
        //        Description = model.Description,
        //        ProviderId = model.ProviderId,
        //        OriginalPrice = model.OriginalPrice ?? model.Price, 
        //        Image = imageBytes,
        //        EstimatedDurationInHours = model.EstimatedDurationInHours,
        //        ServiceRadius = model.ServiceRadius,
        //        ExperienceDetails = model.ExperienceDetails
        //    };

            
        //    await _serviceRepository.AddServiceAsync(service);
        //}


        //public async Task<byte[]> GetServiceImageAsync(string serviceName)
        //{
        //    var service = await _serviceRepository.GetServiceByNameAsync(serviceName);
        //    return service?.Image;
        //}

        public async Task<ProviderDashboardViewModel> GetProviderDashboardAsync(int providerId)
        {
            Provider provider = await _providerRepository.GetProviderWithServicesAsync(providerId);
            if (provider == null) return null;

            User user = await _userProfileService.GetUserByIdAsync(provider.UserId);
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

        //public async Task<ICollection<Service>> GetServicesByProviderIdAsync(int providerId)
        //{
        //    Provider provider = await _providerRepository.GetProviderWithServicesAsync(providerId);

        //    ICollection<Service> services = provider.Services;

        //    return services;
        //}


        //public async Task<(bool Success, string ErrorMessage, int ProviderId)> DeleteServiceAsync(int serviceId)
        //{
            
        //    Service service = await _serviceRepository.GetServiceWithBookingsAsync(serviceId);

        //    if (service == null)
        //    {
        //        return (false, "Service not found.",service.Provider.Id);
        //    }

        //    if (_bookingRepository.HasConfirmedBookings(service))
        //    {
        //        return (false, "You cannot delete this service because there are pending bookings that need to be completed.", service.Provider.Id);
        //    }

        //    await _serviceRepository.RemoveService(service);

        //    return (true, string.Empty, service.Provider.Id);
        //}

        //public async Task<ServiceViewModel> GetServiceByIdAsync(int ProviderId,int ServiceId)
        //{
        //    Provider provider = await _providerRepository.GetProviderWithServicesAsync(ProviderId);
        //    if (provider == null)
        //    {
        //        return null;
        //    }
        //    Service existedservice = provider.Services.FirstOrDefault(s => s.Id == ServiceId);
        //    if (existedservice == null) 
        //    {
        //        return null;
        //    }
        //    List<Review> reviews = await _providerRepository.GetReviewsByServiceIdAsync(existedservice.Id);
        //    var existedBrands = await _providerRepository.GetBrandsByIdsAsync(existedservice.Brands);
            
        //    List<BrandViewModel> Brands = new List<BrandViewModel>();
        //    foreach (var brands in existedBrands)
        //    {
        //        Brands.Add(new BrandViewModel
        //        {
        //            BrandId = brands.Id,
        //            BrandName = brands.Name,
        //        });
        //    }
        //    var viewModel = new ServiceViewModel
        //    {
        //        ServiceId = existedservice.Id,
        //        ProviderId = existedservice.ProviderId,
        //        ServiceName = existedservice.ServiceName,
        //        Category = existedservice.Category,
        //        Description = existedservice.Description,
        //        Price = existedservice.Price,
        //        Brands = Brands,
        //        SelectedBrands = existedservice.Brands,
        //        Reviews = reviews
                
        //    };
        //    return viewModel;
        //}


        //public async Task<(bool Success, string ErrorMessage)> UpdateServiceAsync(ServiceViewModel updatedService)
        //{
        //    var provider = await _providerRepository.GetProviderWithServicesAsync(updatedService.ProviderId);
        //    if (provider == null)
        //    {
        //        return (false, "Provider not found.");
        //    }
        //    var service = provider.Services.FirstOrDefault(s => s.Id == updatedService.ServiceId);
        //    if (service == null)
        //    {
        //        return (false, "Service not found.");
        //    }

        //    service.ServiceName = updatedService.ServiceName;
        //    service.Category = updatedService.Category;
        //    service.Description = updatedService.Description;
        //    service.Price = updatedService.Price;

        //    service.Brands = updatedService.SelectedBrands;

        //    if (updatedService.Image != null)
        //    {
        //        using var memoryStream = new MemoryStream();
        //        await updatedService.Image.CopyToAsync(memoryStream);
        //        service.Image = memoryStream.ToArray();
        //    }

        //    await _serviceRepository.UpdateServiceAsync(service);

        //    await _providerRepository.RemoveProviderFromCacheAsync(provider.Id);

        //    await _providerRepository.GetProviderWithServicesAsync(provider.Id);

        //    return (true, string.Empty);
        //}

        public List<Availability> GetExistingAvailabilities(int providerId)
        {
            return _availabilityRepository.GetAvailabilitiesByProviderId(providerId);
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

                var existingAvailability = await _availabilityRepository.GetAvailabilityAsync(model.ProviderId, date);
                if (existingAvailability == null)
                {
                    var availability = new Availability
                    {
                        ProviderId = model.ProviderId,
                        AvailableDate = date,
                        MaxBookings = model.MaxBookings
                    };
                    await _availabilityRepository.AddAvailabilityAsync(availability);
                }
                else
                {
                    existingAvailability.MaxBookings = model.MaxBookings;
                    await _availabilityRepository.UpdateAvailabilityAsync(existingAvailability);
                }
            }

        }


        public async Task DeleteAvailabilityAsync(int id)
        {
            await _availabilityRepository.DeleteAvailabilityAsync(id);
        }

        public List<ProviderBookingsViewModel> GetTodayBookings(int providerId)
        {
            return _bookingRepository.GetTodayBookings(providerId);
        }

        public List<ProviderBookingsViewModel> GetBookingHistory(int providerId)
        {
            return _bookingRepository.GetBookingHistory(providerId);
        }
        public async Task<Provider> GetProviderByUserId(string UserId)
        {
            return await _providerRepository.GetProviderByUserId(UserId);
        }

        public async Task<List<Slot>> GetAvailableSlotsAsync(int providerId, DateTime date, TimeSpan serviceDuration)
        {
            var provider = await _providerRepository.GetProviderWithServicesAsync(providerId);
            if (provider == null)
                throw new Exception("Provider not found.");

            var availability = await _availabilityRepository.GetAvailabilityAsync(providerId, date);
            if (availability == null)
                throw new Exception("No availability found for the selected date.");

            List<Slot> slots = await GenerateHourlySlotsAsync(provider.StartWorkingHour, provider.EndWorkingHour,availability,serviceDuration);

            await BlockOverlappingSlotsAsync(slots, serviceDuration, providerId, date);

            return slots;
        }
        public async Task<List<Slot>> GenerateHourlySlotsAsync(TimeSpan startWorkingHour, TimeSpan endWorkingHour, Availability availability, TimeSpan ServiceDuration)
        {
            var slots = new List<Slot>();
            var currentTime = startWorkingHour;

            List<Slot> existedslots =await _bookingRepository.GetSlotByAvailabilityId(availability.Id);
            Provider provider = await _providerRepository.GetProviderWithServicesAsync(availability.ProviderId);
            Console.WriteLine($"currentTime: {currentTime}");
            Console.WriteLine($"ServiceDuration: {ServiceDuration}");
            Console.WriteLine($"endWorkingHour: {endWorkingHour}");
            Console.WriteLine($"currentTime + ServiceDuration: {currentTime + ServiceDuration}");
            if (!existedslots.Any())
            {

                while (currentTime + ServiceDuration <= endWorkingHour)
                {
                    var slot = new Slot
                    {
                        Availability = availability,
                        AvailabilityId = availability.Id,
                        StartTime = currentTime,
                        EndTime = currentTime+ ServiceDuration,
                        IsBooked = false 
                    };

                    slots.Add(slot);
                    currentTime = currentTime + ServiceDuration;
                }

                await _bookingRepository.AddSlotsAsync(slots);
                await _providerRepository.SaveAsync();

                return slots;
            }
            else
            {
                return existedslots;
            }
        }

        public async Task BlockOverlappingSlotsAsync(List<Slot> slots, TimeSpan serviceDuration, int providerId, DateTime date)
        {
            var existingSlots = await _bookingRepository.GetSlotsByProviderIdAsync(providerId, date);

            foreach (var slot in slots)
            {
                foreach (var existingSlot in existingSlots)
                {
                    if (existingSlot.IsBooked && IsOverlap(slot, existingSlot, serviceDuration))
                    {
                        slot.IsBooked = true;
                    }
                }
            }

            await _bookingRepository.UpdateSlotsAsync(slots);
            await _providerRepository.SaveAsync();
        }

        private bool IsOverlap(Slot newSlot, Slot existingSlot, TimeSpan serviceDuration)
        {
            var buffer = serviceDuration - TimeSpan.FromHours(1);
            return newSlot.StartTime < existingSlot.EndTime.Add(buffer) &&
                   newSlot.EndTime > existingSlot.StartTime.Subtract(buffer);
        }

        public async Task<Slot> BookSlotAsync(int slotId)
        {
            var slot = await _bookingRepository.GetSlotByIdAsync(slotId);

            if (slot != null && !slot.IsBooked)
            {
                slot.IsBooked = true;
                await _bookingRepository.UpdateSlotAsync(slot);
            }

            return slot;
        }


    }
}
