using System;

namespace OpenShelf.ViewModels.User
{
    /// <summary>
    /// ViewModel used to display the user's profile information and statistics.
    /// </summary>
    public class UserProfileVM
    {
        /// <summary>
        /// The username of the logged-in user.
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// The email address associated with the user.
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// The date when the user account was created.
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Total number of borrowings made by the user.
        /// </summary>
        public int TotalBorrowings { get; set; }

        /// <summary>
        /// Number of books currently borrowed and not yet returned.
        /// </summary>
        public int PendingReturns { get; set; }

        /// <summary>
        /// Total amount of penalties accumulated by the user.
        /// </summary>
        public decimal TotalPenalties { get; set; }
    }
}
