using System.Data;
using System.Web;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ServeEase_v3.Data;
using ServeEase_v3.Models;
using ServeEase_v3.Services;
namespace ServeEase_v3.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;
        private readonly EmailSender _emailSender;
        private readonly ILogger<AccountController> _logger;
        private readonly IUserStore<User> _userStore;
        private readonly ApplicationDbContext _context;
        public AccountController(UserManager<User> userManager, SignInManager<User> signInManager, ILogger<AccountController> logger, IUserStore<User> userStore, EmailSender emailsender,ApplicationDbContext context)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _logger = logger;
            _userStore = userStore;
            _emailSender = emailsender;
            _context = context;
        }

        // GET: Account/Register
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        // POST: Account/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = new User
                {
                    UserName = model.Username,
                    Email = model.Email,
                    Street = model.Street,
                    City = model.City,
                    State = model.State,
                    PostalCode = model.PostalCode,
                    Country = model.Country,
                    Gender = model.Gender,
                    Language = model.Language,
                    PhoneNumber = model.Phone,

                };
                if (model.Photo != null)
                {
                    using (var memoryStream = new MemoryStream())
                    {
                        await model.Photo.CopyToAsync(memoryStream);
                        user.Photo = memoryStream.ToArray();
                    }
                }
                //await _userStore.SetUserNameAsync(user, model.Username, CancellationToken.None);
                var result = await _userManager.CreateAsync(user, model.Password);

                if (result.Succeeded)
                {
                    _logger.LogInformation("User created a new account with password.");
                    await _userManager.AddToRoleAsync(user, model.Role);
                    await _signInManager.SignInAsync(user, isPersistent: false);
                    if (model.Role == "PROVIDER")
                    {
                        return RedirectToAction("ProviderRegistration", "Provider", new { userId = user.Id });
                    }
                    await GenerateAndSendEmailToken(user, "ConfirmEmail", "ConfirmEmail");
                    TempData["Message"] = "Registration successful! Please check your email to confirm your account.";
                    return RedirectToAction("Login");
                }
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }
            else
            {
                return View();
            }
            return View(model);
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {

            if (ModelState.IsValid)
            {
                var user = await _userManager.FindByEmailAsync(model.Email);
                if (user != null)
                {
                    if (!user.EmailConfirmed)
                    {
                        await GenerateAndSendEmailToken(user, "ConfirmEmail", "ConfirmEmail");

                        TempData["Message"] = "Please confirm your mail Id";
                        return RedirectToAction("Login");
                    }

                    var result = await _signInManager.PasswordSignInAsync(user, model.Password, model.RememberMe, lockoutOnFailure: false);
                    
                    if (!await _userManager.IsEmailConfirmedAsync(user))
                    {
                        ModelState.AddModelError(string.Empty, "Please confirm your email before logging in.");
                        return View(model);
                    }
                    if (result.Succeeded)
                    {
                        _logger.LogInformation("User logged in.");
                        var roles = await _userManager.GetRolesAsync(user);
                        if (roles.Contains("Admin"))
                        {
                            return RedirectToAction("ManageProviders", "Admin"); // Redirect to Admin dashboard
                        }
                        else if (roles.Contains("Provider"))
                        {
                            var provider = await _context.Providers
                                                  .FirstOrDefaultAsync(p => p.UserId == user.Id);
                            if (provider != null)
                            {
                                // You can pass the ProviderId to the Provider dashboard
                                return RedirectToAction("ProviderDashboard", "Provider", new { id = provider.Id });
                            }
                            else
                            {
                                // Handle the case where the provider doesn't exist in the database
                                TempData["Message"] = "Provider not found.";
                                return RedirectToAction("Login");
                            } // Redirect to Provider dashboard
                        }
                        return RedirectToAction("Index", "Home");
                    }
                    if (result.IsLockedOut)
                    {
                        _logger.LogWarning("User account locked out.");
                        return View("Lockout");
                    }
                    else
                    {
                        ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                        if(model.Password != user.PasswordHash)
                        {
                            TempData["Message"] = "Invalid Password";
                        }
                        else
                        {
                            TempData["Message"] = "Invalid Email";
                        }
                    }
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                    TempData["Message"] = "User doesn't Exist";
                }
            }
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            _logger.LogInformation("User logged out.");
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public async Task<IActionResult> ConfirmEmail(string userId, string token)
        {
            if (userId == null || token == null)
            {
                return RedirectToAction("Index", "Home");
            }

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return RedirectToAction("Index", "Home");
            }

            var result = await _userManager.ConfirmEmailAsync(user, token);
            if (result.Succeeded)
            {
                return View("EmailConfirmed"); 
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }
        }

        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.FindByEmailAsync(model.Email);
                if (user == null || !(await _userManager.IsEmailConfirmedAsync(user)))
                {
                    if (user == null)
                    {
                        TempData["Message"] = "User Doesn't exist with provided Email";
                        return View();
                    }
                    else
                    {
                        TempData["Message"] = "If your email is registered, you'll receive a password reset link.";
                        return View("ForgotPasswordConfirmation");
                    }
                }

                await GenerateAndSendEmailToken(user, "ResetPassword", "ResetPassword");

                TempData["Message"] = "Password reset link has been sent to your email.";
                return View("ForgotPasswordConfirmation");
            }

            return View(model);
        }

        [HttpGet]
        public IActionResult ResetPassword(string token, string UserID)
        {
            string decodedToken = HttpUtility.UrlDecode(token);
            if (token == null || UserID == null)
            {
                ModelState.AddModelError(string.Empty, "Invalid password reset token.");
                return View();
            }
            return View(new ResetPasswordViewModel { Token = decodedToken, UserId = UserID });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return Ok(ModelState);
            }
            //string decodedToken = HttpUtility.UrlDecode(model.Token);
            var user = await _userManager.FindByIdAsync(model.UserId);
            if (user == null)
            {
                return View("ResetPasswordConfirmation");
            }

            var result = await _userManager.ResetPasswordAsync(user, model.Token, model.Password);
            if (result.Succeeded)
            {
                TempData["Message"] = "Password reset successful.";
                return View("Login");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
            return Ok(ModelState);
        }

        private async Task GenerateAndSendEmailToken(User user, string emailType, string callbackAction)
        {
            var token = "";
            if (callbackAction == "ConfirmEmail")
            {
                token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            }
            else
            {
                token = await _userManager.GeneratePasswordResetTokenAsync(user);
            }
            Console.WriteLine(token);
            var callbackUrl = Url.Action(
                callbackAction,
                "Account",
                new { userId = user.Id, token = token },
                protocol: HttpContext.Request.Scheme);

            string subject;
            if (emailType == "ConfirmEmail")
            {
                subject = "Confirm your email";
            }
            else if (emailType == "ResetPassword")
            {
                subject = "Reset your password";
            }
            else
            {
                subject = "Notification";
            }

            string message;
            if (emailType == "ConfirmEmail")
            {
                message = $"Please confirm your email by clicking here: <a href='{callbackUrl}'>link</a>";
            }
            else if (emailType == "ResetPassword")
            {
                message = $"Please reset your password by clicking here: <a href='{callbackUrl}'>link</a>";
            }
            else
            {   
                message = "No message available.";
            }

            await _emailSender.SendEmailAsync(user.Email, subject, message);
        }
    }
}
