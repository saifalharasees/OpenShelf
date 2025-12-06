using System.Collections.Generic;
using OpenShelf.Models;

namespace OpenShelf.ViewModels
{
    /// <summary>
    /// ViewModel for the public home page (landing page).
    /// Contains general statistics and latest books.
    /// </summary>
    public class PublicHomeVM
    {
        /// <summary>
        /// Total number of books in the library.
        /// </summary>
        public int TotalBooks { get; set; }

        /// <summary>
        /// Number of books that are currently available to borrow.
        /// </summary>
        public int AvailableBooks { get; set; }

        /// <summary>
        /// Total number of categories.
        /// </summary>
        public int CategoriesCount { get; set; }

        /// <summary>
        /// List of the newest books added to the library.
        /// </summary>
        public List<Book> LatestBooks { get; set; }
    }
}
