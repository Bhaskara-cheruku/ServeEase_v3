using ServeEase_v3.Models;
using ServeEase_v3.Repositories.Interfaces;
using ServeEase_v3.Services.Interfaces;

namespace ServeEase_v3.Services
{
    public class ReviewService:IReviewService
    {
        private readonly IServiceRepository _serviceRepository;

        public ReviewService(IServiceRepository serviceRepository)
        {
            _serviceRepository = serviceRepository;
        }

        public void SubmitReview(int bookingId, int serviceId, string reviewText, int rating)
        {
            
            if (rating < 1 || rating > 5)
            {
                throw new ArgumentException("Rating must be between 1 and 5.");
            }

            var review = new Review
            {
                BookingId = bookingId,
                ServiceId = serviceId,
                ReviewText = reviewText,
                Rating = rating,
                ReviewedOn = DateTime.Now
            };

            _serviceRepository.AddReview(review);
        }
    }
}