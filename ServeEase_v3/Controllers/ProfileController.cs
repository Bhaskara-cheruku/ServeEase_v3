using System.Net;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using Microsoft.Extensions.Caching.Memory;
using ServeEase_v3.Models;

namespace ServeEase_v3.Controllers
{

    public class ProfileController : BaseController
    {
        private readonly UserProfileService _profileService;
        private readonly ApplicationDbContext _context;
        private readonly IBookingService _bookingService;
        private readonly ICartService _cartService;
        private readonly IReviewService _reviewService;
        private readonly IProviderService _providerService;
        private readonly IMemoryCache _cache;
        public ProfileController(IBookingService bookingService, IReviewService reviewService, ICartService cartService, UserProfileService profileService, ApplicationDbContext context, CategoryService categoryService, IProviderService providerService,IMemoryCache cache) : base(categoryService, profileService)
        {
            _profileService = profileService;
            _context = context;
            _bookingService = bookingService;
            _cartService = cartService;
            _reviewService = reviewService;
            _providerService = providerService;
            _cache = cache;
        }
       
    }
}
