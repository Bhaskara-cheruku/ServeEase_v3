using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authentication;

namespace ServeEase_v3.Models
{
    public class LoginViewModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        public string Password { get; set; }
        public bool RememberMe { get; set; }
        public IEnumerable<AuthenticationScheme>? Schemes { get; set; }
    }
}
