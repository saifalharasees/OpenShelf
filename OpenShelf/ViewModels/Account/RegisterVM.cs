using System.ComponentModel.DataAnnotations;

namespace OpenShelf.ViewModels.Account
{
    /// <summary>
    /// ViewModel used for user registration.
    /// Represents all required fields for creating a new account.
    /// </summary>
    public class RegisterVM
    {
        /// <summary>
        /// User's full name.
        /// </summary>
        [Required(ErrorMessage = "Full name is required.")]
        [Display(Name = "Full Name")]
        public string FullName { get; set; }

        /// <summary>
        /// Email address used for the account.
        /// </summary>
        [Required(ErrorMessage = "Email address is required.")]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        [Display(Name = "Email Address")]
        public string Email { get; set; }

        /// <summary>
        /// Password for the new account.
        /// </summary>
        [Required(ErrorMessage = "Password is required.")]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters.")]
        [Display(Name = "Password")]
        public string Password { get; set; }

        /// <summary>
        /// Password confirmation to ensure both passwords match.
        /// </summary>
        [Required(ErrorMessage = "Confirm password is required.")]
        [Compare("Password", ErrorMessage = "Passwords do not match.")]
        [Display(Name = "Confirm Password")]
        public string ConfirmPassword { get; set; }
    }
}
