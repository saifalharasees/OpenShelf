using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using OpenShelf.Models;

namespace OpenShelf.Data
{
    /// <summary>
    /// Application database context.
    /// Inherits from IdentityDbContext to include ASP.NET Core Identity tables.
    /// </summary>
    public class AppDbContext : IdentityDbContext<IdentityUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // ================================
        // Application Entities (DbSets)
        // ================================

        /// <summary>
        /// Books table
        /// </summary>
        public DbSet<Book> Books { get; set; }

        /// <summary>
        /// Categories table
        /// </summary>
        public DbSet<Category> Categories { get; set; }

        /// <summary>
        /// Penalties table (late fees)
        /// </summary>
        public DbSet<Penalty> Penalties { get; set; }

        /// <summary>
        /// Users' reviews for books
        /// </summary>
        public DbSet<Review> Reviews { get; set; }

        /// <summary>
        /// System activity logs (borrow, return, penalty…)
        /// </summary>
        public DbSet<ActivityLog> ActivityLogs { get; set; }

        /// <summary>
        /// Borrowing records for users
        /// </summary>
        public DbSet<BorrowingRecord> BorrowingRecords { get; set; }

        /// <summary>
        /// Book reservation queue
        /// </summary>
        public DbSet<Reservation> Reservations { get; set; }

        /// <summary>
        /// User notifications
        /// </summary>
        public DbSet<Notification> Notifications { get; set; }
    }
}
