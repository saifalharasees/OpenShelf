using System.ComponentModel.DataAnnotations;

namespace OpenShelf.Models
{
    /// <summary>
    /// Represents a book category (e.g., History, Science, Novel...)
    /// </summary>
    public class Category
    {
        public int CategoryId { get; set; }

        /// <summary>
        /// Category name (required).
        /// </summary>
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        /// <summary>
        /// Navigation: Books belonging to this category.
        /// </summary>
        public List<Book> Books { get; set; }
    }
}
