using ServeEase_v3.Models;
using ServeEase_v3.Repositories.Interfaces;
using ServeEase_v3.Services.Interfaces;

namespace ServeEase_v3.Services
{
    public class BookingService : IBookingService
    {
        private readonly IServiceRepository _serviceRepository;

        public BookingService(IServiceRepository serviceRepository)
        {
            _serviceRepository = serviceRepository;
        }

        public async Task<List<string>> GetCategoriesAsync()
        {
            return await _serviceRepository.GetDistinctCategoriesAsync();
        }

        public async Task<List<Service>> GetServicesAsync(string category, string query)
        {
            return await _serviceRepository.GetServicesAsync(category, query);
        }

        public async Task<BookingViewModel> GetServiceDetailsAsync(int id)
        {
            var service = await _serviceRepository.GetServiceWithProviderAsync(id);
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
                if (booking.BookingDate < DateTime.Now.Date && booking.Status != "Completed")
                {
                    booking.Status = "Completed";
                }
            }
            await _serviceRepository.UpdateBookingsAsync(bookings);
        }
    }
}
