using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using ServeEase_v3.Services;

namespace ServeEase_v3.Controllers
{
    public class BaseController : Controller
    {
        private readonly CategoryService _categoryService;

        public BaseController(CategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var categories = _categoryService.GetCategoriesAsync().Result;
            ViewBag.Categories = categories;
            base.OnActionExecuting(context);
        }
    }
}
