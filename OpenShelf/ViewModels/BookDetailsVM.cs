using OpenShelf.Models;

namespace OpenShelf.ViewModels
{
    /// <summary>
    /// ViewModel used to pass detailed book information to the Book Details view.
    /// </summary>
    public class BookDetailsVM
    {
        /// <summary>
        /// The book entity that contains full information such as title, author, category, etc.
        /// </summary>
        public Book Book { get; set; }
    }
}
