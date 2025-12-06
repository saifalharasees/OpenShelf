using System;

namespace OpenShelf.ViewModels.User
{
    /// <summary>
    /// ViewModel used to display a user's penalties.
    /// Represents a single penalty entry.
    /// </summary>
    public class MyPenaltiesVM
    {
        /// <summary>
        /// The title of the book related to this penalty.
        /// </summary>
        public string BookTitle { get; set; }

        /// <summary>
        /// The penalty amount applied to the user.
        /// </summary>
        public decimal Amount { get; set; }

        /// <summary>
        /// The date when the penalty was created.
        /// </summary>
        public DateTime CreatedAt { get; set; }
    }
}
