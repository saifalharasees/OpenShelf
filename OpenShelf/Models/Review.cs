using Microsoft.AspNetCore.Identity;
using System;
using System.ComponentModel.DataAnnotations;

namespace OpenShelf.Models
{
    /// <summary>
    /// Represents a user review for a specific book.
    /// Includes rating, comment, and timestamp.
    /// </summary>
    public class Review
    {
        public int ReviewId { get; set; }

        /// <summary>
        /// The ID of the user who wrote the review.
        /// </summary>
        public string UserId { get; set; }
        public IdentityUser User { get; set; }

        /// <summary>
        /// The ID of the book being reviewed.
        /// </summary>
        public int BookId { get; set; }
        public Book Book { get; set; }

        /// <summary>
        /// Rating from 1 to 5.
        /// </summary>
        [Range(1, 5)]
        public int Rating { get; set; }

        /// <summary>
        /// Optional text comment written by the user.
        /// </summary>
        public string Comment { get; set; }

        /// <summary>
        /// The date the review was created.
        /// </summary>
        public DateTime CreatedAt { get; set; }
    }
}
