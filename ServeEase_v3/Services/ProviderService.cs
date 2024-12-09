using Microsoft.EntityFrameworkCore;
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
            // Create a new provider instance and map the values from the model
            var provider = new Provider
            {
                UserId = model.UserId,
                BusinessName = model.BusinessName,
                StartWorkingHour = model.StartWorkingHour,   // New field
                EndWorkingHour = model.EndWorkingHour,
                IsApproved = false
            };
            // Add the provider to the repository (database)
            await _providerRepository.AddProviderAsync(provider);
            // Return the provider's Id after saving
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

            // Check if an image was uploaded
            if (model.Image != null)
            {
                using (var memoryStream = new MemoryStream())
                {
                    // Copy the uploaded image to the memory stream
                    await model.Image.CopyToAsync(memoryStream);
                    imageBytes = memoryStream.ToArray();  // Convert image to byte array
                }
            }

            // Create a new service object and map properties from the view model
            var service = new Service
            {
                ServiceName = model.ServiceName,
                Price = model.Price,
                Category = model.Category,
                Description = model.Description,
                ProviderId = model.ProviderId,
                OriginalPrice = model.OriginalPrice ?? model.Price, // Use original price if provided, else use price
                Image = imageBytes,
                EstimatedDurationInHours = model.EstimatedDurationInHours,
                ServiceRadius = model.ServiceRadius,
                ExperienceDetails = model.ExperienceDetails
            };

            // Handle brands (assuming a many-to-many relationship)
            // Loop through selected brand IDs and associate them with the service
            //foreach (var brandId in model.SelectedBrands)
            //{
            //    var brand = await _brandRepository.GetBrandByIdAsync(brandId); // Retrieve brand from the repository
            //    if (brand != null)
            //    {
            //        service.Brands.Add(brand);  // Add the brand to the service's Brands collection
            //    }
            //}

            // Save the service to the database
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




       

        // Helper method to generate 1-hour slots
        //private List<Slot> GenerateHourlySlots(TimeSpan startWorkingHour, TimeSpan endWorkingHour)
        //{
        //    var slots = new List<Slot>();
        //    var currentTime = startWorkingHour;

        //    while (currentTime.Add(TimeSpan.FromHours(1)) <= endWorkingHour)
        //    {
        //        slots.Add(new Slot
        //        {
        //            StartTime = currentTime,
        //            EndTime = currentTime.Add(TimeSpan.FromHours(1))
        //        });
        //        currentTime = currentTime.Add(TimeSpan.FromHours(1));
        //    }

        //    return slots;
        //}

        //// Helper method to block overlapping slots
        //private void BlockOverlappingSlots(List<Slot> slots, TimeSpan serviceDuration, Availability availability)
        //{
        //    foreach (var slot in slots)
        //    {
        //        foreach (var existingSlot in availability.Slots)
        //        {
        //            if (existingSlot.IsBooked && IsOverlap(slot, existingSlot, serviceDuration))
        //            {
        //                slot.IsBooked = true;
        //            }
        //        }
        //    }
        //}

        //// Helper method to check if slots overlap
        //private bool IsOverlap(Slot newSlot, Slot existingSlot, TimeSpan serviceDuration)
        //{
        //    var buffer = serviceDuration - TimeSpan.FromHours(1);
        //    return newSlot.StartTime < existingSlot.EndTime.Add(buffer) &&
        //           newSlot.EndTime > existingSlot.StartTime.Subtract(buffer);
        //}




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








        //public List<Slot> GenerateSlots(TimeSpan start, TimeSpan end, int durationInMinutes, DateTime date)
        //{
        //    var slots = new List<Slot>();
        //    var currentStart = date.Date.Add(start);
        //    var currentEnd = currentStart.AddMinutes(durationInMinutes);

        //    while (currentEnd.TimeOfDay <= end)
        //    {
        //        slots.Add(new Slot
        //        {
        //            StartTime = currentStart.TimeOfDay,  // Convert DateTime to TimeSpan
        //            EndTime = currentEnd.TimeOfDay,      // Convert DateTime to TimeSpan
        //            IsBooked = false
        //        });

        //        currentStart = currentEnd;
        //        currentEnd = currentStart.AddMinutes(durationInMinutes);
        //    }

        //    return slots;
        //}




        ////public void BlockSlots(List<Slot> slots, DateTime selectedSlotStartTime, double estimatedDurationInMinutes)
        ////{
        ////    var estimatedEndTime = selectedSlotStartTime.AddMinutes(estimatedDurationInMinutes);

        ////    foreach (var slot in slots)
        ////    {
        ////        if (slot.StartTime < estimatedEndTime && slot.EndTime > selectedSlotStartTime)
        ////        {
        ////            slot.IsBooked = true;
        ////        }
        ////    }
        ////}
        //public void BlockSlots(List<Slot> slots, DateTime selectedSlotStartTime, double estimatedDurationInMinutes)
        //{
        //    var estimatedEndTime = selectedSlotStartTime.AddMinutes(estimatedDurationInMinutes);

        //    foreach (var slot in slots)
        //    {
        //        // Combine the date of selectedSlotStartTime with slot.StartTime and slot.EndTime
        //        var slotStartDateTime = selectedSlotStartTime.Date + slot.StartTime;
        //        var slotEndDateTime = selectedSlotStartTime.Date + slot.EndTime;

        //        if (slotStartDateTime < estimatedEndTime && slotEndDateTime > selectedSlotStartTime)
        //        {
        //            slot.IsBooked = true;
        //        }
        //    }
        //}

        public async Task<List<Slot>> GetAvailableSlotsAsync(int providerId, DateTime date, TimeSpan serviceDuration)
        {
            var provider = await _providerRepository.GetProviderWithServicesAsync(providerId);
            if (provider == null)
                throw new Exception("Provider not found.");

            var availability = await _providerRepository.GetAvailabilityAsync(providerId, date);
            if (availability == null)
                throw new Exception("No availability found for the selected date.");

            // Generate 1-hour slots based on provider's working hours
            List<Slot> slots = await GenerateHourlySlotsAsync(provider.StartWorkingHour, provider.EndWorkingHour,availability,serviceDuration);

            // Block overlapping slots based on existing bookings
            await BlockOverlappingSlotsAsync(slots, serviceDuration, providerId, date);

            return slots;
        }
        public async Task<List<Slot>> GenerateHourlySlotsAsync(TimeSpan startWorkingHour, TimeSpan endWorkingHour, Availability availability, TimeSpan ServiceDuration)
        {
            var slots = new List<Slot>();
            var currentTime = startWorkingHour;

            List<Slot> existedslots =await _providerRepository.GetSlotByAvailability(availability.Id);
            Provider provider = await _providerRepository.GetProviderWithServicesAsync(availability.ProviderId);

            if (existedslots.Count != 0)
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

                // Save the generated slots to the database
                await _providerRepository.AddSlotsAsync(slots);
                await _providerRepository.SaveAsync(); // Persist the changes

                return slots;
            }
            else
            {
                return existedslots;
            }
        }


        // Block overlapping slots based on existing booked slots
        public async Task BlockOverlappingSlotsAsync(List<Slot> slots, TimeSpan serviceDuration, int providerId, DateTime date)
        {
            var existingSlots = await _providerRepository.GetSlotsByProviderIdAsync(providerId, date);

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

            // Save the updated status of slots only once
            await _providerRepository.UpdateSlotsAsync(slots);
            await _providerRepository.SaveAsync();
        }


        // Helper method to check if two slots overlap
        private bool IsOverlap(Slot newSlot, Slot existingSlot, TimeSpan serviceDuration)
        {
            var buffer = serviceDuration - TimeSpan.FromHours(1);
            return newSlot.StartTime < existingSlot.EndTime.Add(buffer) &&
                   newSlot.EndTime > existingSlot.StartTime.Subtract(buffer);
        }

        // Book a slot (mark it as booked)
        public async Task<Slot> BookSlotAsync(int slotId)
        {
            var slot = await _providerRepository.GetSlotByIdAsync(slotId);

            if (slot != null && !slot.IsBooked)
            {
                slot.IsBooked = true;
                await _providerRepository.UpdateSlotAsync(slot); // Save the changes
            }

            return slot;
        }


    }
}
