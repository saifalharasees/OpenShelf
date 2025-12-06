namespace OpenShelf.ViewModels.User
{
    /// <summary>
    /// ViewModel used to show a user's borrowing history.
    /// Represents a single borrowing record summary.
    /// </summary>
    public class MyBorrowingsVM
    {
        /// <summary>
        /// Unique identifier for the borrowing record.
        /// </summary>
        public int BorrowingRecordId { get; set; }

        /// <summary>
        /// The title of the borrowed book.
        /// </summary>
        public string BookTitle { get; set; }

        /// <summary>
        /// The date the user borrowed the book.
        /// </summary>
        public DateTime BorrowDate { get; set; }

        /// <summary>
        /// The due date when the book must be returned.
        /// </summary>
        public DateTime DueDate { get; set; }

        /// <summary>
        /// The date the book was actually returned.
        /// Null when the book has not yet been returned.
        /// </summary>
        public DateTime? ReturnDate { get; set; }

        /// <summary>
        /// Indicates whether the book has been returned.
        /// </summary>
        public bool IsReturned { get; set; }
    }
}
