using Microsoft.AspNetCore.Mvc.Rendering;
using OpenShelf.Models;
using System.Collections.Generic;

namespace OpenShelf.ViewModels
{
    /// <summary>
    /// ViewModel used to display and filter books in the Books list page.
    /// Includes books, categories, search filters, and dropdown list items.
    /// </summary>
    public class BooksListVM
    {
        /// <summary>
        /// List of books to display in the view.
        /// </summary>
        public List<Book> Books { get; set; }

        /// <summary>
        /// List of all available categories (used for filtering).
        /// </summary>
        public List<Category> Categories { get; set; }

        /// <summary>
        /// Search text used to filter books by title.
        /// </summary>
        public string? Search { get; set; }

        /// <summary>
        /// Selected category ID used for filtering.
        /// </summary>
        public int? CategoryId { get; set; }

        /// <summary>
        /// List of SelectListItem to populate category dropdown filters.
        /// </summary>
        public List<SelectListItem> CategoryList { get; set; }
    }
}
