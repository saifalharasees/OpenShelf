using Microsoft.AspNetCore.Identity;

namespace OpenShelf.Models
{
    /// <summary>
    /// Represents a borrowing transaction for a book.
    /// Tracks borrow, due, and return dates along with the user and book.
    /// </summary>
    public class BorrowingRecord
    {
        public int BorrowingRecordId { get; set; }

        /// <summary>
        /// The ID of the user who borrowed the book.
        /// </summary>
        public string UserId { get; set; }
        public IdentityUser User { get; set; }

        /// <summary>
        /// The ID of the borrowed book.
        /// </summary>
        public int BookId { get; set; }
        public Book Book { get; set; }

        /// <summary>
        /// Date when the book was borrowed.
        /// </summary>
        public DateTime BorrowDate { get; set; }

        /// <summary>
        /// The date the book must be returned by.
        /// </summary>
        public DateTime DueDate { get; set; }

        /// <summary>
        /// Actual return date (null if not returned yet).
        /// </summary>
        public DateTime? ReturnDate { get; set; }

        /// <summary>
        /// Indicates whether the book has been returned.
        /// </summary>
        public bool IsReturned { get; set; }
    }
}
