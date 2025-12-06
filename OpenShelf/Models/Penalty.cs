using Microsoft.AspNetCore.Identity;

namespace OpenShelf.Models
{
    /// <summary>
    /// Represents a penalty assigned to a user for late book returns.
    /// </summary>
    public class Penalty
    {
        public int PenaltyId { get; set; }

        /// <summary>
        /// The ID of the user who received the penalty.
        /// </summary>
        public string UserId { get; set; }
        public IdentityUser User { get; set; }

        /// <summary>
        /// Reference to the borrowing record that caused the penalty.
        /// </summary>
        public int BorrowingRecordId { get; set; }
        public BorrowingRecord BorrowingRecord { get; set; }

        /// <summary>
        /// Penalty amount (calculated based on late days).
        /// </summary>
        public decimal Amount { get; set; }

        /// <summary>
        /// Date when the penalty was created.
        /// </summary>
        public DateTime CreatedAt { get; set; }
    }
}
