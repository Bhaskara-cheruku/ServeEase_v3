using Microsoft.Extensions.Caching.Memory;
using ServeEase_v3.Models;
using ServeEase_v3.Services.Interfaces;

namespace ServeEase_v3.Services
{
    public class BookingService : IBookingService
    {
        private readonly IServiceRepository _serviceRepository;
        private readonly IMemoryCache _cache;
        private readonly IProviderRepository _providerRepository;
        private static readonly Random _random = new Random();
        private readonly EmailSender _emailSender;
        private readonly IBookingRepository _bookingRepository;
        private readonly IServiceManagementService _serviceManagementService; 
        public BookingService(IServiceRepository serviceRepository, IMemoryCache cache, IProviderRepository providerRepository,EmailSender emailSender,IBookingRepository bookingRepository, IServiceManagementService serviceManagementService)
        {
            _serviceRepository = serviceRepository;
            _cache = cache;
            _providerRepository = providerRepository;
            _emailSender = emailSender;
            _bookingRepository = bookingRepository;
            _serviceManagementService = serviceManagementService;

        }

        public async Task<List<string>> GetCategoriesAsync()

        {
            if (!_cache.TryGetValue($"Categories", out List<string> categories))
            {
                categories = await _serviceRepository.GetDistinctCategoriesAsync();
                _cache.Set($"Categories", categories, TimeSpan.FromMinutes(30));
            }
            return categories;
        }

        

        public async Task<List<Service>> GetServicesAsync(string category, string query, decimal? minPrice, decimal? maxPrice, string sortBy, string location, int? radius)
        {
            // Load all services only once
            List<Service> services = (await _serviceManagementService.GetAllServicesAsync())
                .Where(s => s.Provider.IsApproved && s.IsActive)
                .ToList();

            // Apply category filter if provided
            if (!string.IsNullOrEmpty(category))
            {
                services = services.Where(s => s.ServiceName.Contains(category, StringComparison.OrdinalIgnoreCase) || s.Description.Contains(category, StringComparison.OrdinalIgnoreCase) || s.Category == category).ToList();
            }

            // Apply query filter if provided
            if (!string.IsNullOrEmpty(query))
            {
                services = services.Where(s => s.ServiceName.Contains(query, StringComparison.OrdinalIgnoreCase) || s.Description.Contains(query, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            // Apply price filters if provided
            if (minPrice.HasValue)
                services = services.Where(s => s.Price >= minPrice.Value).ToList();

            if (maxPrice.HasValue)
                services = services.Where(s => s.Price <= maxPrice.Value).ToList();

            // Apply location-based distance filter if location and radius are provided
            if (!string.IsNullOrEmpty(location) && radius.HasValue)
            {
                var coordinates = location.Split(',');
                if (coordinates.Length == 2 && double.TryParse(coordinates[0], out double userLat) && double.TryParse(coordinates[1], out double userLon))
                {
                    services = services
                        .Where(s => GetDistance(userLat, userLon, s.Latitude, s.Longitude) <= radius.Value)
                        .ToList();
                }
            }

            // Apply sorting if needed
            if (sortBy == "priceAsc")
                services = services.OrderBy(s => s.Price).ToList();
            else if (sortBy == "priceDesc")
                services = services.OrderByDescending(s => s.Price).ToList();

            return services;
        }

        private double GetDistance(double lat1, double lon1, double lat2, double lon2)
        {
            const double R = 6371; // Radius of the Earth in km
            double dLat = ToRadians(lat2 - lat1);
            double dLon = ToRadians(lon2 - lon1);

            double a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                       Math.Cos(ToRadians(lat1)) * Math.Cos(ToRadians(lat2)) *
                       Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
            double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

            return R * c; // Distance in kilometers
        }

        private double ToRadians(double angle)
        {
            return angle * Math.PI / 180;
        }

        public async Task<BookingViewModel> GetServiceDetailsAsync(int id)
        {
            List<Service> Services = await _serviceManagementService.GetAllServicesAsync();

            Service service = null;
            foreach (Service s in Services)
            {
                if (s.Id == id)
                {
                    service = s;
                    break;
                }
            }

            if (service == null)
            {
                return null;
            }

            List<DateTime> availableDates = await _bookingRepository.GetAvailableDatesAsync(service.ProviderId);
            List<Review> reviews = await _providerRepository.GetReviewsByServiceIdAsync(service.Id);
            var model = new BookingViewModel
            {
                service = service,
                AvailableDates = availableDates,
                BookingDate = DateTime.Now,
                reviews = reviews
            };

            return model;
        }
        public async Task<Service> GetRebookingService(int id)
        {
            List<Service> Services = await _serviceManagementService.GetAllServicesAsync();
            Service service = Services.FirstOrDefault(s => s.Id == id);
            return service;
        }

        public async Task<bool> IsServiceAvailableAsync(int providerId, DateTime date)
        {
            return await _bookingRepository.IsServiceAvailableAsync(providerId, date);
        }

        public async Task<List<Booking>> GetMyBookingsAsync(string userId)
        {
            if (!_cache.TryGetValue($"BookingsOf_{userId}", out List<Booking> UserBookings))
            {
                UserBookings = await _bookingRepository.GetUserBookingsAsync(userId);
                _cache.Set($"User_{userId}", UserBookings, TimeSpan.FromMinutes(30));
            }
            return UserBookings;
        }

        public async Task MarkCompletedBookingsAsync(List<Booking> bookings)
        {
            if (bookings == null || !bookings.Any())
            {
                return;
            }
            foreach (var booking in bookings)
            {
                if (booking.BookingDate < DateTime.Now.Date && booking.Status != BookingStatus.Completed)
                {
                    booking.Status = BookingStatus.Completed;
                }
            }

            await _bookingRepository.UpdateBookingsAsync(bookings);
        }

        public async Task<List<Slot>> GetSlotsbyIdAsync(List<CartItemViewModel> model)
        {
            List<Slot> slots = new List<Slot>();
            foreach (CartItemViewModel cartItem in model)
            {
                slots.Add(await _bookingRepository.GetSlotByIdAsync(cartItem.SlotId));
            }
            return slots;
        }

        public async Task<bool> CancelBookingAsync(int bookingId, string cancellationReason)
        {

            Booking booking = await _bookingRepository.GetBookingByIdAsync(bookingId);
            Slot slot = await _bookingRepository.GetSlotByIdAsync(booking.SlotId);
            _cache.Remove($"BookingCache_{booking.Service.ProviderId}");
            if (booking == null || booking.IsCanceled)
            {
                return false;
            }

            booking.IsCanceled = true;
            booking.CancellationReason = cancellationReason;
            booking.CanceledAt = DateTime.Now;
            booking.Status = BookingStatus.Cancelled;
            slot.IsBooked = false;
            await _bookingRepository.UpdateSlotAsync(slot);
            await _bookingRepository.UpdateBookingAsync(booking);
            return true;
        }


        public async Task<RescheduleViewModel> GetRescheduleViewModelAsync(int bookingId)
        {
            var booking = await _bookingRepository.GetBookingByIdAsync(bookingId);

            if (booking == null)
            {
                return null; // Booking not found
            }

            var availableDates = await _bookingRepository.GetAvailableDatesAsync(booking.Service.ProviderId);
            List<Slot> availableSlots = await _bookingRepository.GetAvailableSlotsAsync(booking.ServiceId, booking.BookingDate);
            return new RescheduleViewModel
            {
                BookingId = booking.Id,
                ServiceName = booking.Service.ServiceName,
                AvailableDates = availableDates,
                AvailableSlots = availableSlots
            };
        }

        public async Task<bool> RescheduleBookingAsync(RescheduleViewModel model)
        {
            var booking = await _bookingRepository.GetBookingByIdAsync(model.BookingId);

            if (booking != null)
            {
                booking.BookingDate = model.SelectedDate ?? booking.BookingDate;
                booking.SlotId = model.SelectedSlotId;
                await _bookingRepository.UpdateBookingAsync(booking);
                return true;
            }

            return false;
        }


        public async Task<string> GenerateAndSendOtpAsync(int bookingId, string customerEmail)
        {
            string otp = _random.Next(100000, 999999).ToString();
            _serviceRepository.StoreOtp(bookingId, otp);

            await SendOtpEmail(customerEmail, otp);

            return otp;
        }

        public async Task<bool> VerifyOtp(int bookingId, string enteredOtp)
        {
            string storedOtp = _serviceRepository.RetrieveOtp(bookingId);

            if (storedOtp != null && storedOtp == enteredOtp)
            {
                _serviceRepository.RemoveOtp(bookingId);
                Booking booking = await _bookingRepository.GetBookingByIdAsync(bookingId);
                booking.IsServiceStarted = true;
                await _providerRepository.SaveAsync();
                _cache.Remove($"BookingCache_{booking.Service.ProviderId}");
                return true;
            }

            return false;
        }
        public async Task EndService(int bookingId)
        {
            Booking booking = await _bookingRepository.GetBookingByIdAsync(bookingId);
            booking.Status = BookingStatus.Completed;
            _cache.Remove($"BookingCache_{booking.Service.ProviderId}");
            await _providerRepository.SaveAsync();
        }
        private async Task SendOtpEmail(string email, string otp)
        {
            string subject = "Your OTP for Service Verification";
            string message = $"Your OTP is: {otp}";

            await _emailSender.SendEmailAsync(email, subject, message);
        }



    }
}
