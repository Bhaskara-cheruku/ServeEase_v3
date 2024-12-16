using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ServeEase_v3.Controllers
{
    public class UserProfileController : BaseController
    {
        private readonly UserProfileService _profileService;

        public UserProfileController(UserProfileService profileService, CategoryService categoryService)
            : base(categoryService, profileService)
        {
            _profileService = profileService;
        }


        public async Task<IActionResult> Index()
        {
            var user = await _profileService.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            return View(user);
        }
        
        [HttpGet]
        public async Task<IActionResult> Edit()
        {
            var user = await _profileService.GetUserAsync(User);
            if (user == null)
            {
                return NotFound();
            }

            return PartialView("_EditFormPartial", user);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(User model)
        {
            ModelState.Remove("Addresses");
            if (!ModelState.IsValid)
            {
                return Ok(ModelState);
            }

            User user = await _profileService.GetUserAsync(User);

            if (user == null)
            {
                return NotFound();
            }

            if (model.Photo == null)
            {
                model.Photo = user.Photo;
            }

            var result = await _profileService.UpdateUserAsync(user, model);

            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Unable to update user due to concurrency issues.");
                return View("Index", model);
            }

            return RedirectToAction("Index");
        }



        //[HttpPost]
        //public async Task<IActionResult> AddAddress(UserAddress address, string ReturnPage)
        //{
        //    string userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        //    var result = await _profileService.AddUserAddressAsync(address, userId);

        //    if (result)
        //    {
        //        TempData["SuccessMessage"] = "Address added successfully!";
        //    }
        //    else
        //    {
        //        TempData["ErrorMessage"] = "Error adding address.";
        //    }

        //    return RedirectToAction(ReturnPage == "Cart" ? "Cart" : "Index");
        //}


        //[HttpGet]
        //public async Task<IActionResult> EditAddress(int id)
        //{
        //    string userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        //    UserAddress address = await _profileService.GetAddressAsync(userId, id);

        //    if (address == null)
        //    {
        //        return NotFound();
        //    }

        //    return View(address);
        //}

        //[HttpPost]
        //public async Task<IActionResult> EditAddress(UserAddress address)
        //{

        //    UserAddress existingAddress = await _profileService.GetAddressAsync(User.FindFirstValue(ClaimTypes.NameIdentifier), address.Id);
        //    _cache.Remove($"User_{User.FindFirstValue(ClaimTypes.NameIdentifier)}");
        //    if (existingAddress != null)
        //    {
        //        existingAddress.AddressLine1 = address.AddressLine1;
        //        existingAddress.AddressLine2 = address.AddressLine2;
        //        existingAddress.City = address.City;
        //        existingAddress.State = address.State;
        //        existingAddress.PostalCode = address.PostalCode;
        //        existingAddress.IsPrimary = address.IsPrimary;

        //        await _context.SaveChangesAsync();
        //        TempData["SuccessMessage"] = "Address updated successfully!";
        //    }

        //    return RedirectToAction("Index");
        //}

        //[HttpGet]
        //public async Task<IActionResult> DeleteAddress(int id)
        //{
        //    UserAddress existingAddress = await _profileService.GetAddressAsync(User.FindFirstValue(ClaimTypes.NameIdentifier), id);
        //    if (existingAddress == null)
        //    {
        //        return NotFound();
        //    }
        //    string userId = GetLoggedInUserId();
        //    _cache.Remove($"User_{User.FindFirstValue(ClaimTypes.NameIdentifier)}");
        //    _context.UserAddresses.Remove(existingAddress);
        //    _context.SaveChanges();
        //    return RedirectToAction("Index");
        //}


        [HttpPost]
        public async Task<IActionResult> AddAddress(UserAddress address, string ReturnPage)
        {
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var result = await _profileService.AddUserAddressAsync(address, userId);

            TempData[result ? "SuccessMessage" : "ErrorMessage"] = result
                ? "Address added successfully!"
                : "Error adding address.";

            if(ReturnPage == "Cart")
            {
                return RedirectToAction("Cart","Cart");
            }

            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> EditAddress(int id)
        {
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var address = await _profileService.GetAddressAsync(userId, id);

            if (address == null)
            {
                return NotFound();
            }

            return View(address);
        }

        [HttpPost]
        public async Task<IActionResult> EditAddress(UserAddress address)
        {
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var result = await _profileService.UpdateAddressAsync(address, userId);

            TempData[result ? "SuccessMessage" : "ErrorMessage"] = result
                ? "Address updated successfully!"
                : "Error updating address.";

            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> DeleteAddress(int id)
        {
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var result = await _profileService.DeleteAddressAsync(userId, id);

            TempData[result ? "SuccessMessage" : "ErrorMessage"] = result
                ? "Address deleted successfully!"
                : "Error deleting address.";

            return RedirectToAction("Index");
        }
    }
}
