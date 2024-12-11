namespace ServeEase_v3.Services.Interfaces
{
    public interface IReviewService
    {
        void SubmitReview(int bookingId, int serviceId, string reviewText, int rating,string username);
    }
}
