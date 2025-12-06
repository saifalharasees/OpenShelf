using System.ComponentModel.DataAnnotations;

namespace OpenShelf.ViewModels.User
{
    /// <summary>
    /// ViewModel used for updating a user's profile information.
    /// </summary>
    public class UpdateProfileVM
    {
        /// <summary>
        /// The full name of the user.
        /// </summary>
        [Required]
        public string FullName { get; set; }

        /// <summary>
        /// The user's email address.
        /// </summary>
        [Required]
        [EmailAddress]
        public string Email { get; set; }
    }
}
