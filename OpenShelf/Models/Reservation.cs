using Microsoft.AspNetCore.Identity;
using System;

namespace OpenShelf.Models
{
    /// <summary>
    /// Represents a reservation made by a user for a specific book.
    /// Handles queue ordering, status tracking, and expiration rules.
    /// </summary>
    public class Reservation
    {
        public int ReservationId { get; set; }

        // ================================
        // User
        // ================================
        /// <summary>
        /// The ID of the user who created the reservation.
        /// </summary>
        public string UserId { get; set; }
        public IdentityUser User { get; set; }

        // ================================
        // Book
        // ================================
        /// <summary>
        /// The ID of the reserved book.
        /// </summary>
        public int BookId { get; set; }
        public Book Book { get; set; }

        // ================================
        // Reservation Info
        // ================================

        /// <summary>
        /// The date the reservation was created.
        /// </summary>
        public DateTime ReservationDate { get; set; } = DateTime.Now;

        /// <summary>
        /// Status of the reservation:
        /// Pending   = waiting in queue
        /// Ready     = book is available for pickup
        /// Completed = user borrowed the book
        /// Cancelled = cancelled manually or auto-expired
        /// </summary>
        public string Status { get; set; } = "Pending";

        /// <summary>
        /// Queue position for this reservation.
        /// Determines pickup priority.
        /// </summary>
        public int QueuePosition { get; set; }

        /// <summary>
        /// When the reservation was marked as "Ready".
        /// Used for expiration timing.
        /// </summary>
        public DateTime? ReadyAt { get; set; }

        /// <summary>
        /// Number of hours before a "Ready" reservation expires.
        /// Default is 72 hours.
        /// </summary>
        public int ExpireHours { get; set; } = 72;
    }
}
