
namespace ServeEase_v3.Services
{
    public class ReviewService:IReviewService
    {
        private readonly IServiceRepository _serviceRepository;

        public ReviewService(IServiceRepository serviceRepository)
        {
            _serviceRepository = serviceRepository;
        }

        public async void SubmitReview(int bookingId, int serviceId, string reviewText, int rating, string username)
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
                ReviewedOn = DateTime.Now,
                UserName=username
            };

            _serviceRepository.AddReview(review);
        }
    }
}