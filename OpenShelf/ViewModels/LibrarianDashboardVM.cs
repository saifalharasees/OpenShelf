using System.Collections.Generic;
using OpenShelf.Models;

namespace OpenShelf.ViewModels
{
    /// <summary>
    /// ViewModel used for the Librarian Dashboard.
    /// Contains summarized data relevant to library staff.
    /// </summary>
    public class LibrarianDashboardVM
    {
        /// <summary>
        /// Total number of books in the system.
        /// </summary>
        public int TotalBooks { get; set; }

        /// <summary>
        /// Total number of books currently borrowed (not returned yet).
        /// </summary>
        public int BorrowedBooks { get; set; }

        /// <summary>
        /// Total number of users in the system.
        /// </summary>
        public int TotalUsers { get; set; }

        /// <summary>
        /// List of the most recent borrowing records.
        /// </summary>
        public List<BorrowingRecord> LastBorrowings { get; set; }
    }
}
