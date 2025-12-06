using System.Collections.Generic;
using OpenShelf.Models;

namespace OpenShelf.ViewModels
{
    /// <summary>
    /// ViewModel used to provide dashboard summary information
    /// for both Admin and Librarian dashboards.
    /// </summary>
    public class DashboardVM
    {
        /// <summary>
        /// Total number of books in the system.
        /// </summary>
        public int TotalBooks { get; set; }

        /// <summary>
        /// Total number of categories in the library.
        /// </summary>
        public int TotalCategories { get; set; }

        /// <summary>
        /// Total number of registered users.
        /// </summary>
        public int TotalUsers { get; set; }

        /// <summary>
        /// Number of books currently borrowed (not returned yet).
        /// </summary>
        public int BorrowedBooks { get; set; }

        /// <summary>
        /// Number of books that are overdue.
        /// </summary>
        public int LateBooks { get; set; }

        /// <summary>
        /// List of the latest borrowing records (e.g., last 5 borrowings).
        /// </summary>
        public List<BorrowingRecord> LastBorrowings { get; set; }

        /// <summary>
        /// List of the latest penalties issued to users.
        /// </summary>
        public List<Penalty> LastPenalties { get; set; }
    }
}
