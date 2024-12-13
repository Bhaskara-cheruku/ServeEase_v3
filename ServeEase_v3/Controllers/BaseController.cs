using ServeEase_v3.Models;

namespace ServeEase_v3.Controllers
{
    public class BaseController : Controller
    {
        private readonly CategoryService _categoryService;
        private readonly UserProfileService _profileService;

        public BaseController(CategoryService categoryService, UserProfileService profileService)
        {
            _categoryService = categoryService;
            _profileService = profileService;
        }
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var categories = _categoryService.GetCategoriesAsync().Result;
            ViewBag.Categories = categories;
            base.OnActionExecuting(context);
        }
        public string GetLoggedInUserId()
        {
            var userId = User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return userId != null ? userId : null;
        }
        public async  Task<User> GetLoginUser(string userId)
        {
            return  await _profileService.GetUserByIdAsync(userId);

        }
    }
}
