using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using OpenShelf.Data;
using OpenShelf.Models;
using OpenShelf.ViewModels;
using OpenShelf.ViewModels.User;
using System.Linq;
using System.Threading.Tasks;

namespace OpenShelf.Controllers
{
    public class HomeController : Controller
    {
        //Read Only
        private readonly AppDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public HomeController(AppDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // =====================================================================================
        //                                      HOME
        // =====================================================================================
        public IActionResult Index() => View();


        // =====================================================================================
        //                          BOOK LIST + SEARCH + FILTER
        // =====================================================================================
        /// <summary>
        /// Displays all books with optional search and category filter.
        /// </summary>
        public IActionResult Books(string? search, int? categoryId)
        {
            var books = _context.Books
                .Include(b => b.Category)
                .AsQueryable();

            // Filter by search
            if (!string.IsNullOrWhiteSpace(search))
                books = books.Where(b => b.Title.Contains(search));

            // Filter by category
            if (categoryId.HasValue && categoryId > 0)
                books = books.Where(b => b.CategoryId == categoryId);

            var categories = _context.Categories.ToList();

            return View(new BooksListVM
            {
                Books = books.ToList(),
                Categories = categories,
                Search = search,
                CategoryId = categoryId,
                CategoryList = categories.Select(c => new SelectListItem
                {
                    Value = c.CategoryId.ToString(),
                    Text = c.Name
                }).ToList()
            });
        }


        // =====================================================================================
        //                                   BOOK DETAILS
        // =====================================================================================
        /// <summary>
        /// Displays detailed information for a specific book.
        /// </summary>
        public IActionResult BookDetails(int id)
        {
            var book = _context.Books
                .Include(b => b.Category)
                .FirstOrDefault(b => b.BookId == id);

            if (book == null) return NotFound();

            return View(new BookDetailsVM { Book = book });
        }


        // =====================================================================================
        //                                   BORROW (MEMBER)
        // =====================================================================================

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Borrow(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null) return NotFound();

            if (book.AvailableCopies > 0)
                return View(book);

            TempData["Error"] = "This book is unavailable. You can reserve it.";
            return RedirectToAction("Reserve", new { id });
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmBorrow(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            var book = await _context.Books.FindAsync(id);

            if (book == null) return NotFound();

            // Book unavailable at final moment
            if (book.AvailableCopies <= 0)
            {
                TempData["Error"] = "This book is no longer available.";
                return RedirectToAction("BookDetails", new { id });
            }

            // Create borrow record
            var record = new BorrowingRecord
            {
                UserId = user.Id,
                BookId = id,
                BorrowDate = DateTime.Now,
                DueDate = DateTime.Now.AddDays(7),
                IsReturned = false
            };

            _context.BorrowingRecords.Add(record);
            book.AvailableCopies--;

            // Log activity
            _context.ActivityLogs.Add(new ActivityLog
            {
                UserId = user.Id,
                BookId = id,
                Action = "Borrow (Member)",
                Date = DateTime.Now
            });

            await _context.SaveChangesAsync();

            TempData["Success"] = "Book borrowed successfully.";
            return RedirectToAction("MyBorrowings");
        }


        // =====================================================================================
        //                                   RESERVATION
        // =====================================================================================

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Reserve(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null) return NotFound();

            if (book.AvailableCopies <= 0)
                return View(book);

            TempData["Error"] = "This book is available, you can borrow it directly.";
            return RedirectToAction("BookDetails", new { id });
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmReserve(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            var book = await _context.Books.FindAsync(id);
            if (book == null) return NotFound();

            // Determine queue position
            int position = await _context.Reservations
                .Where(r => r.BookId == id && r.Status == "Pending")
                .CountAsync() + 1;

            var reservation = new Reservation
            {
                UserId = user.Id,
                BookId = id,
                Status = "Pending",
                QueuePosition = position,
                ReservationDate = DateTime.Now
            };

            _context.Reservations.Add(reservation);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Reservation confirmed. Queue position: #{position}";
            return RedirectToAction("MyReservations");
        }

        /// <summary>
        /// Cancel a user reservation (only if still pending).
        /// </summary>
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> CancelReservation(int id)
        {
            var user = await _userManager.GetUserAsync(User);

            var reservation = await _context.Reservations
                .FirstOrDefaultAsync(r => r.ReservationId == id && r.UserId == user.Id);

            if (reservation == null)
                return NotFound();

            if (reservation.Status != "Pending")
            {
                TempData["Error"] = "Only pending reservations can be cancelled.";
                return RedirectToAction("MyReservations");
            }

            reservation.Status = "Cancelled";
            await _context.SaveChangesAsync();

            TempData["Success"] = "Reservation cancelled successfully.";
            return RedirectToAction("MyReservations");
        }


        // =====================================================================================
        //                       INTERNAL: CHECK RESERVATION QUEUE
        // =====================================================================================

        /// <summary>
        /// Checks the reservation queue when a book is returned
        /// and sets the next pending reservation to READY.
        /// </summary>
        private async Task CheckReservationQueue(int bookId)
        {
            var waiting = await _context.Reservations
                .Include(r => r.Book)
                .Where(r => r.BookId == bookId && r.Status == "Pending")
                .OrderBy(r => r.QueuePosition)
                .FirstOrDefaultAsync();

            if (waiting == null) return;

            waiting.Status = "Ready";

            // Add notification
            _context.Notifications.Add(new Notification
            {
                UserId = waiting.UserId,
                Title = "Book Ready",
                Message = $"Your reserved book '{waiting.Book.Title}' is now available.",
                Date = DateTime.Now,
                IsRead = false
            });

            await _context.SaveChangesAsync();
        }


        // =====================================================================================
        //                 AUTO-CANCEL READY RESERVATIONS AFTER 72 HOURS
        // =====================================================================================

        private async Task AutoCancelReadyReservations()
        {
            var now = DateTime.Now;

            // Reservations expired after 72 hours
            var expired = await _context.Reservations
                .Include(r => r.Book)
                .Where(r => r.Status == "Ready" &&
                            r.ReservationDate.AddHours(72) < now)
                .ToListAsync();

            if (!expired.Any()) return;

            foreach (var res in expired)
            {
                res.Status = "Cancelled";

                // Add cancellation notification
                _context.Notifications.Add(new Notification
                {
                    UserId = res.UserId,
                    Title = "Reservation Cancelled",
                    Message = $"Your reservation for '{res.Book.Title}' has expired after 72 hours.",
                    Date = DateTime.Now,
                    IsRead = false
                });

                // Move next pending reservation to READY
                var next = await _context.Reservations
                    .Where(r => r.BookId == res.BookId && r.Status == "Pending")
                    .OrderBy(r => r.QueuePosition)
                    .FirstOrDefaultAsync();

                if (next != null)
                {
                    next.Status = "Ready";
                    _context.Notifications.Add(new Notification
                    {
                        UserId = next.UserId,
                        Title = "Book Ready",
                        Message = $"Your reserved book '{next.Book.Title}' is now available.",
                        Date = DateTime.Now,
                        IsRead = false
                    });
                }
                else
                {
                    // If no one is waiting -> return the copy back
                    res.Book.AvailableCopies++;
                }
            }

            await _context.SaveChangesAsync();
        }


        // =====================================================================================
        //                       BORROW FROM RESERVATION (READY ONLY)
        // =====================================================================================

        [Authorize]
        public async Task<IActionResult> BorrowFromReservation(int id)
        {
            var user = await _userManager.GetUserAsync(User);

            var reservation = await _context.Reservations
                .Include(r => r.Book)
                .FirstOrDefaultAsync(r => r.ReservationId == id && r.UserId == user.Id);

            if (reservation == null)
            {
                TempData["Error"] = "Reservation not found.";
                return RedirectToAction("MyReservations");
            }

            if (reservation.Status != "Ready")
            {
                TempData["Error"] = "This reservation is not ready yet.";
                return RedirectToAction("MyReservations");
            }

            var book = reservation.Book;

            if (book.AvailableCopies <= 0)
            {
                TempData["Error"] = "No copies available right now.";
                return RedirectToAction("MyReservations");
            }

            // Create borrow record
            var record = new BorrowingRecord
            {
                UserId = user.Id,
                BookId = book.BookId,
                BorrowDate = DateTime.Now,
                DueDate = DateTime.Now.AddDays(7),
                IsReturned = false
            };

            _context.BorrowingRecords.Add(record);
            book.AvailableCopies--;

            reservation.Status = "Completed";

            // Fix queue positions
            var others = await _context.Reservations
                .Where(r => r.BookId == book.BookId &&
                            r.Status == "Pending" &&
                            r.QueuePosition > reservation.QueuePosition)
                .ToListAsync();

            foreach (var r in others)
                r.QueuePosition--;

            await _context.SaveChangesAsync();

            TempData["Success"] = "You have successfully borrowed the book.";
            return RedirectToAction("MyBorrowings");
        }


        // =====================================================================================
        //                                  RETURN BOOK
        // =====================================================================================

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Return(int id)
        {
            var user = await _userManager.GetUserAsync(User);

            var record = await _context.BorrowingRecords
                .Include(r => r.Book)
                .FirstOrDefaultAsync(r =>
                    r.BorrowingRecordId == id &&
                    r.UserId == user.Id &&
                    !r.IsReturned);

            if (record == null)
                return NotFound();

            return View(new MyBorrowingsVM
            {
                BorrowingRecordId = record.BorrowingRecordId,
                BookTitle = record.Book.Title,
                BorrowDate = record.BorrowDate,
                DueDate = record.DueDate
            });
        }


        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ReturnBook(int id)
        {
            var user = await _userManager.GetUserAsync(User);

            var record = await _context.BorrowingRecords
                .Include(r => r.Book)
                .FirstOrDefaultAsync(r =>
                    r.BorrowingRecordId == id && r.UserId == user.Id);

            if (record == null)
                return NotFound();

            if (record.IsReturned)
                return RedirectToAction("MyBorrowings");

            record.IsReturned = true;
            record.ReturnDate = DateTime.Now;
            record.Book.AvailableCopies++;

            if (record.ReturnDate > record.DueDate)
            {
                int diff = (record.ReturnDate.Value - record.DueDate).Days;

                if (diff > 0)
                {
                    _context.Penalties.Add(new Penalty
                    {
                        UserId = user.Id,
                        BorrowingRecordId = record.BorrowingRecordId,
                        Amount = diff * 1.00m,
                        CreatedAt = DateTime.Now
                    });
                }
            }

            await _context.SaveChangesAsync();
            // Check next reservation
            await CheckReservationQueue(record.BookId);

            return RedirectToAction("MyBorrowings");
        }

            // =====================================================================================
            //                             NOTIFICATIONS API (JSON)
            // =====================================================================================

            [Authorize]
           public async Task<IActionResult> GetNotifications()
        {
            var user = await _userManager.GetUserAsync(User);

            var items = await _context.Notifications
                .Where(n => n.UserId == user.Id && !n.IsRead)
                .OrderByDescending(n => n.Date)
                .Take(10)
                .Select(n => new
                {
                    n.Title,
                    n.Message,
                    Date = n.Date.ToString("yyyy-MM-dd HH:mm")
                })
                .ToListAsync();

            return Json(new
            {
                count = items.Count,
                items
            });
        }


        // =====================================================================================
        //                                   PROFILE
        // =====================================================================================

        [Authorize]
        public async Task<IActionResult> Profile()
        {
            var user = await _userManager.GetUserAsync(User);

            return View(new UserProfileVM
            {
                UserName = user.UserName,
                Email = user.Email,
                CreatedAt = DateTime.Now,
                TotalBorrowings = await _context.BorrowingRecords.CountAsync(b => b.UserId == user.Id),
                PendingReturns = await _context.BorrowingRecords.CountAsync(b => b.UserId == user.Id && b.ReturnDate == null),
                TotalPenalties = await _context.Penalties
                    .Where(p => p.UserId == user.Id)
                    .SumAsync(p => (decimal?)p.Amount) ?? 0
            });
        }


        // =====================================================================================
        //                              USER: MY BORROWINGS
        // =====================================================================================

        [Authorize]
        public async Task<IActionResult> MyBorrowings()
        {
            var user = await _userManager.GetUserAsync(User);

            var list = _context.BorrowingRecords
                .Include(r => r.Book)
                .Where(r => r.UserId == user.Id)
                .OrderByDescending(r => r.BorrowDate)
                .Select(r => new MyBorrowingsVM
                {
                    BorrowingRecordId = r.BorrowingRecordId,
                    BookTitle = r.Book.Title,
                    BorrowDate = r.BorrowDate,
                    DueDate = r.DueDate,
                    ReturnDate = r.ReturnDate,
                    IsReturned = r.IsReturned
                })
                .ToList();

            return View(list);
        }


        // =====================================================================================
        //                                   MY PENALTIES
        // =====================================================================================

        [Authorize]
        public async Task<IActionResult> MyPenalties()
        {
            var user = await _userManager.GetUserAsync(User);

            var list = _context.Penalties
                .Include(p => p.BorrowingRecord)
                .ThenInclude(br => br.Book)
                .Where(p => p.UserId == user.Id)
                .OrderByDescending(p => p.CreatedAt)
                .Select(p => new MyPenaltiesVM
                {
                    BookTitle = p.BorrowingRecord.Book.Title,
                    Amount = p.Amount,
                    CreatedAt = p.CreatedAt
                })
                .ToList();

            return View(list);
        }


        // =====================================================================================
        //                                 MY RESERVATIONS
        // =====================================================================================

        [Authorize]
        public async Task<IActionResult> MyReservations()
        {
            // Auto-clean expired READY reservations
            await AutoCancelReadyReservations();

            var user = await _userManager.GetUserAsync(User);

            var list = await _context.Reservations
                .Include(r => r.Book)
                .Where(r => r.UserId == user.Id)
                .OrderBy(r => r.QueuePosition)
                .ToListAsync();

            return View(list);
        }
    }
}
