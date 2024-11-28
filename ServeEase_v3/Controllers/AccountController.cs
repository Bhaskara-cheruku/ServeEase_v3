using System.Data;
using System.Security.Claims;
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

        private readonly ApplicationDbContext _context;
        public AccountController(UserManager<User> userManager, SignInManager<User> signInManager, EmailSender emailsender,ApplicationDbContext context)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            //_logger = logger;
            //_userStore = userStore;
            _emailSender = emailsender;
            _context = context;
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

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
               
                var result = await _userManager.CreateAsync(user, model.Password);

                if (result.Succeeded)
                {
                   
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
        public async Task<IActionResult> Login()
        {
            var loginVM = new LoginViewModel()
            {
                Schemes = await _signInManager.GetExternalAuthenticationSchemesAsync()
            };
            return View(loginVM);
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
                        ModelState.AddModelError(string.Empty, "Please confirm your email before logging in.");

                        model.Schemes = await _signInManager.GetExternalAuthenticationSchemesAsync();
                        
                        return View(model);
                    }

                    var result = await _signInManager.PasswordSignInAsync(user, model.Password, false, lockoutOnFailure: false);
                    
                    if (result.Succeeded)
                    {
                        var roles = await _userManager.GetRolesAsync(user);
                        if (roles.Contains("Admin"))
                        {
                            return RedirectToAction("ManageProviders", "Admin");
                        }
                        else if (roles.Contains("Provider"))
                        {
                            var provider = await _context.Providers
                                                  .FirstOrDefaultAsync(p => p.UserId == user.Id);
                            if (provider != null)
                            {
                                
                                return RedirectToAction("ProviderDashboard", "Provider", new { id = provider.Id });
                            }
                            
                        }
                        return RedirectToAction("Index", "Home");
                    }
                   
                    else
                    {
                        if(model.Password != user.PasswordHash)
                        {
                            ModelState.AddModelError(string.Empty, "Invalid Password");
                            model.Schemes = await _signInManager.GetExternalAuthenticationSchemesAsync();
                        }
                        else
                        {
                            ModelState.AddModelError(string.Empty, "Invalid Email");
                        }
                    }
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "User doesn't Exist");
                    model.Schemes = await _signInManager.GetExternalAuthenticationSchemesAsync();
                    return View();
                }
            }
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            //_logger.LogInformation("User logged out.");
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



        [HttpGet]
        public IActionResult GoogleLogin(String provider, String returnUrl = "")
        {
            var redirectUrl = Url.Action("GoogleLoginCallBack", "Account", new { ReturnUrl = returnUrl });
            var properties = _signInManager.ConfigureExternalAuthenticationProperties(provider, redirectUrl);
            properties.Items["prompt"] = "select_account";
            return new ChallengeResult(provider, properties);
        }

        //public async Task<IActionResult> GoogleLoginCallBack(string remoteError, String returnUrl = "")
        //{
        //    var loginVM = new LoginViewModel()
        //    {
        //        Schemes = await _signInManager.GetExternalAuthenticationSchemesAsync()
        //    };
        //    if (remoteError != null)
        //    {
        //        ModelState.AddModelError("", $"Error from google login provider : {remoteError}");
        //        return View("Login", loginVM);
        //    }
        //    var info = await _signInManager.GetExternalLoginInfoAsync();
        //    if (info == null)
        //    {
        //        ModelState.AddModelError("", $"Error from google login provider : {remoteError}");
        //        return View("Login", loginVM);
        //    }
        //    //var user = await _userManager.FindByEmailAsync(info.Principal?.FindFirst(ClaimTypes.Email)?.Value);
        //    //await _signInManager.SignInAsync(user, isPersistent: false);
        //    //return RedirectToAction("Index", "Home");
        //    return RedirectToAction("Login", loginVM);
        //}

        public async Task<IActionResult> GoogleLoginCallBack(string remoteError, string returnUrl = "")
        {
            var loginVM = new LoginViewModel
            {
                Schemes = await _signInManager.GetExternalAuthenticationSchemesAsync()
            };

            if (remoteError != null)
            {
                ModelState.AddModelError("", $"Error from Google login provider: {remoteError}");
                return View("Login", loginVM);
            }

            var info = await _signInManager.GetExternalLoginInfoAsync();
            if (info == null)
            {
                ModelState.AddModelError("", "Error loading external login information.");
                return View("Login", loginVM);
            }

            var email = info.Principal?.FindFirst(ClaimTypes.Email)?.Value;
            var user = await _userManager.FindByEmailAsync(email);

            if (user == null)
            {
                ModelState.AddModelError("", "No user associated with this Google account.");
                return View("Login", loginVM);
            }

            if (!user.EmailConfirmed)
            {
                await GenerateAndSendEmailToken(user, "ConfirmEmail", "ConfirmEmail");
                ModelState.AddModelError("", "Please confirm your email before logging in.");
                return View("Login", loginVM);
            }

            await _signInManager.SignInAsync(user, isPersistent: false);

            var roles = await _userManager.GetRolesAsync(user);
            if (roles.Contains("Admin"))
            {
                return RedirectToAction("ManageProviders", "Admin");
            }
            else if (roles.Contains("Provider"))
            {
                var provider = await _context.Providers.FirstOrDefaultAsync(p => p.UserId == user.Id);
                if (provider != null)
                {
                    return RedirectToAction("ProviderDashboard", "Provider", new { id = provider.Id });
                }
            }

            return RedirectToAction("Index", "Home");
        }


    }
}
