namespace ServeEase_v3.ViewModels
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Username is required.")]
        [RegularExpression(@"^[a-zA-Z0-9\-@]+$", ErrorMessage = "Username can only contain letters, numbers, hyphens (-), and at symbols (@).")]
        public string Username { get; set; }

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email address.")]
        public string Email { get; set; }

        [Required]
        [DataType(DataType.Password)]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} characters long.", MinimumLength = 8)]
        public string Password { get; set; }

        [Required(ErrorMessage = "Phone number is required.")]
        [RegularExpression(@"^[1-9]\d{9}$", ErrorMessage = "Phone number must be exactly 10 digits and should not start with 0.")]
        public string Phone { get; set; }

        [Required(ErrorMessage = "Role is required.")]
        public string Role { get; set; }
        [Required(ErrorMessage = "Street is required.")]
        public string Street { get; set; }
        [Required(ErrorMessage = "City is required.")]
        public string City { get; set; }
        [Required(ErrorMessage = "State is required.")]
        public string State { get; set; }
        [Required(ErrorMessage = "Postal code is required.")]

        [RegularExpression(@"^\d{6}$", ErrorMessage = "Invalid pincode format. It should be a 6-digit number.")]
        public string PostalCode { get; set; }
        [Required(ErrorMessage = "Country is required.")]
        public string Country { get; set; }
        [Required(ErrorMessage = "Language is required.")]
        public string Language { get; set; }
        [Required(ErrorMessage = "Gender is required.")]
        public string Gender { get; set; }
        public IFormFile? Photo { get; set; }
        public byte[]? PhotoData { get; set; }
    }
}
