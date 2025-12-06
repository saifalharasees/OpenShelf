using System.ComponentModel.DataAnnotations;

namespace OpenShelf.ViewModels.Account
{
    /// <summary>
    /// ViewModel used for user login.
    /// Contains email, password, and remember-me option.
    /// </summary>
    public class LoginVM
    {
        /// <summary>
        /// User's email address used for login.
        /// </summary>
        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        public string Email { get; set; }

        /// <summary>
        /// User's password.
        /// </summary>
        [Required(ErrorMessage = "Password is required.")]
        public string Password { get; set; }

        /// <summary>
        /// Indicates whether the user wants to stay signed in.
        /// </summary>
        public bool RememberMe { get; set; }
    }
}
