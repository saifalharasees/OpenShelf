using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OpenShelf.Data;
using OpenShelf.Models;

namespace OpenShelf.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,Librarian")]
    public class BorrowingRecordsController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public BorrowingRecordsController(AppDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // ==========================================
        // LIST ALL BORROWING RECORDS
        // ==========================================
        public async Task<IActionResult> Index()
        {
            var records = await _context.BorrowingRecords
                .Include(b => b.Book)       // Load related book
                .Include(b => b.User)       // Load related user
                .OrderByDescending(r => r.BorrowDate)
                .ToListAsync();

            return View(records);
        }

        // ==========================================
        // BORROW PAGE (GET)
        // Displays the borrowing form
        // ==========================================
        public IActionResult Borrow()
        {
            ViewBag.Users = _userManager.Users.ToList();
            ViewBag.Books = _context.Books.Where(b => b.AvailableCopies > 0).ToList();
            return View();
        }

        // ==========================================
        // BORROW ACTION (POST)
        // Creates a borrowing record
        // ==========================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Borrow(string userId, int bookId)
        {
            // Basic validation
            if (string.IsNullOrEmpty(userId) || bookId <= 0)
            {
                TempData["Error"] = "Please select a valid user and book.";
                return RedirectToAction(nameof(Borrow));
            }

            var book = _context.Books.FirstOrDefault(b => b.BookId == bookId);
            if (book == null)
            {
                TempData["Error"] = "Book not found.";
                return RedirectToAction(nameof(Borrow));
            }

            if (book.AvailableCopies <= 0)
            {
                TempData["Error"] = "Book is not available.";
                return RedirectToAction(nameof(Borrow));
            }

            // Create borrowing record
            var record = new BorrowingRecord
            {
                UserId = userId,
                BookId = bookId,
                BorrowDate = DateTime.Now,
                DueDate = DateTime.Now.AddDays(7),
                IsReturned = false
            };

            _context.BorrowingRecords.Add(record);

            // Decrease available copies
            book.AvailableCopies--;

            // Log activity
            _context.ActivityLogs.Add(new ActivityLog
            {
                UserId = userId,
                BookId = bookId,
                Action = "Borrowed Book",
                Date = DateTime.Now
            });

            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        // ==========================================
        // RETURN PAGE (GET)
        // Displays returning details for a specific record
        // ==========================================
        public async Task<IActionResult> Return(int id)
        {
            var record = await _context.BorrowingRecords
                .Include(b => b.Book)
                .Include(b => b.User)
                .FirstOrDefaultAsync(r => r.BorrowingRecordId == id);

            if (record == null)
                return NotFound();

            return View(record);
        }

        // ==========================================
        // RETURN BOOK (POST)
        // Confirms the return, updates copies, logs activity, calculates penalties
        // ==========================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ReturnConfirmed(int id)
        {
            var record = _context.BorrowingRecords
                .Include(b => b.Book)
                .FirstOrDefault(r => r.BorrowingRecordId == id);

            if (record == null)
                return NotFound();

            if (record.IsReturned)
            {
                TempData["Error"] = "This book was already returned.";
                return RedirectToAction(nameof(Index));
            }

            // Update return info
            record.ReturnDate = DateTime.Now;
            record.IsReturned = true;

            // Restore available copies
            if (record.Book != null)
                record.Book.AvailableCopies++;

            // Calculate penalty if book is late
            if (record.ReturnDate > record.DueDate)
            {
                var daysLate = (record.ReturnDate.Value - record.DueDate).Days;
                decimal penaltyAmount = daysLate * 1m; // 1 currency unit per day

                var penalty = new Penalty
                {
                    BorrowingRecordId = record.BorrowingRecordId,
                    UserId = record.UserId,
                    Amount = penaltyAmount,
                    CreatedAt = DateTime.Now
                };

                _context.Penalties.Add(penalty);
            }

            // Log return action
            _context.ActivityLogs.Add(new ActivityLog
            {
                UserId = record.UserId,
                BookId = record.BookId,
                Action = "Returned Book",
                Date = DateTime.Now
            });

            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
    }
}
