using Microsoft.AspNetCore.Identity;

namespace OpenShelf.Models
{
    /// <summary>
    /// Represents a system activity log record.
    /// Logs actions related to books and users (borrow, return, penalties, etc.)
    /// </summary>
    public class ActivityLog
    {
        public int ActivityLogId { get; set; }

        /// <summary>
        /// The ID of the user who performed the action.
        /// </summary>
        public string UserId { get; set; }
        public IdentityUser User { get; set; }

        /// <summary>
        /// The related book ID.
        /// </summary>
        public int BookId { get; set; }
        public Book Book { get; set; }

        /// <summary>
        /// Description of the action (Borrow, Return, Penalty, etc.)
        /// </summary>
        public string Action { get; set; }

        /// <summary>
        /// The date when the action occurred.
        /// </summary>
        public DateTime Date { get; set; }
    }
}
