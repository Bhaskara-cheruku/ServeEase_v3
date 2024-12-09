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
        public BookingService(IServiceRepository serviceRepository, IMemoryCache cache, IProviderRepository providerRepository)
        {
            _serviceRepository = serviceRepository;
            _cache = cache;
            _providerRepository = providerRepository;
        }

        public async Task<List<string>> GetCategoriesAsync()
        {
            return await _serviceRepository.GetDistinctCategoriesAsync();
        }
        private static List<Service> _allServices;
        public async Task<List<Service>> GetServicesAsync(string category, string query)
        {
                // Load all services only once
                _allServices = await _serviceRepository.GetServicesAsync(category, query);
            
            return _allServices;
        }

        public async Task<BookingViewModel> GetServiceDetailsAsync(int id)
        {
            List<Service> Services = _allServices;
            Service service = null;
            foreach (var s in Services) {
                   if(s.Id == id)
                {
                    service = s;
                    break;
                }
            }

            if (service == null)
            {
                return null;
            }

            var availableDates = await _serviceRepository.GetAvailableDatesAsync(service.ProviderId);

            var model = new BookingViewModel
            {
                service = service,
                AvailableDates = availableDates,
                BookingDate = DateTime.Now
            };

            return model;
        }

        public async Task<bool> IsServiceAvailableAsync(int providerId, DateTime date)
        {
            return await _serviceRepository.IsServiceAvailableAsync(providerId, date);
        }

        public async Task<List<Booking>> GetMyBookingsAsync(string userId)
        {
            return await _serviceRepository.GetUserBookingsAsync(userId);
        }

        public async Task MarkCompletedBookingsAsync(List<Booking> bookings)
        {
            foreach (var booking in bookings)
            {
                if (booking.BookingDate < DateTime.Now.Date && booking.Status != BookingStatus.Completed)
                {
                    booking.Status = BookingStatus.Completed;
                }
            }
            await _serviceRepository.UpdateBookingsAsync(bookings);
        }

        public async Task<bool> CancelBookingAsync(int bookingId, string cancellationReason)
        {
            
            var booking = await _serviceRepository.GetBookingByIdAsync(bookingId);
            var slot = await _providerRepository.GetSlotByIdAsync(booking.SlotId);
            _cache.Remove($"BookingCache_{booking.Service.ProviderId}");
            if (booking == null || booking.IsCanceled)
            {
                return false; 
            }

            booking.IsCanceled = true;
            booking.CancellationReason = cancellationReason;
            booking.CanceledAt = DateTime.Now;
            booking.Status = BookingStatus.Cancelled;
            slot.IsBooked=false;
            await _providerRepository.UpdateSlotAsync(slot);
            await _serviceRepository.UpdateBookingAsync(booking);
            return true;
        }


        public async Task<RescheduleViewModel> GetRescheduleViewModelAsync(int bookingId)
        {
            var booking = await _serviceRepository.GetBookingByIdAsync(bookingId);

            if (booking == null)
            {
                return null; // Booking not found
            }

            var availableDates = await _serviceRepository.GetAvailableDatesAsync(booking.Service.ProviderId);
            List<Slot> availableSlots = await _serviceRepository.GetAvailableSlotsAsync(booking.ServiceId,booking.BookingDate);
            return new RescheduleViewModel
            {
                BookingId = booking.Id,
                ServiceName = booking.Service.ServiceName,
                AvailableDates = availableDates,
                AvailableSlots=availableSlots
            };
        }

        public async Task<bool> RescheduleBookingAsync(RescheduleViewModel model)
        {
            var booking = await _serviceRepository.GetBookingByIdAsync(model.BookingId);

            if (booking != null)
            {
                booking.BookingDate = model.SelectedDate ?? booking.BookingDate;
                booking.SlotId = model.SelectedSlotId;
                await _serviceRepository.UpdateBookingAsync(booking);
                return true;
            }

            return false; 
        }
    }
}
