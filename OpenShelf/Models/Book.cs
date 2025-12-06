using System.ComponentModel.DataAnnotations;

namespace OpenShelf.Models
{
    /// <summary>
    /// Represents a book in the library system.
    /// Includes metadata, category link, stock tracking, and related navigation data.
    /// </summary>
    public class Book
    {
        public int BookId { get; set; }

        /// <summary>
        /// Book title.
        /// </summary>
        [Required]
        [MaxLength(150)]
        public string Title { get; set; }

        /// <summary>
        /// Author name.
        /// </summary>
        [Required]
        [MaxLength(120)]
        public string Author { get; set; }

        /// <summary>
        /// Optional description of the book.
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Category foreign key.
        /// </summary>
        public int CategoryId { get; set; }
        public Category Category { get; set; }

        /// <summary>
        /// Total number of copies stored.
        /// </summary>
        public int TotalCopies { get; set; }

        /// <summary>
        /// Number of available copies for borrowing.
        /// </summary>
        public int AvailableCopies { get; set; }

        /// <summary>
        /// Price for renting the book.
        /// </summary>
        public decimal RentalPrice { get; set; }

        // ============================
        // Navigation Properties
        // ============================

        /// <summary>
        /// Borrowing records linked to this book.
        /// </summary>
        public List<BorrowingRecord> BorrowingRecords { get; set; }

        /// <summary>
        /// Reservations made for this book.
        /// </summary>
        public List<Reservation> Reservations { get; set; }

        /// <summary>
        /// User reviews for this book.
        /// </summary>
        public List<Review> Reviews { get; set; }

        /// <summary>
        /// Activity logs related to this book.
        /// </summary>
        public List<ActivityLog> ActivityLogs { get; set; }
    }
}
