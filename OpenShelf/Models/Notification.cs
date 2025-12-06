using Microsoft.AspNetCore.Identity;

namespace OpenShelf.Models
{
    /// <summary>
    /// Represents a user notification (e.g., book ready, reservation expired, penalties).
    /// </summary>
    public class Notification
    {
        public int NotificationId { get; set; }

        /// <summary>
        /// The user who receives the notification.
        /// </summary>
        public string UserId { get; set; }
        public IdentityUser User { get; set; }

        /// <summary>
        /// Short title of the notification.
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// Full message body.
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// When the notification was created.
        /// </summary>
        public DateTime Date { get; set; }

        /// <summary>
        /// Whether the user has opened/read it.
        /// </summary>
        public bool IsRead { get; set; }
    }
}
