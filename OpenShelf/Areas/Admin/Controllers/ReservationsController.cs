using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OpenShelf.Data;
using OpenShelf.Models;

namespace OpenShelf.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,Librarian")]
    public class ReservationsController : Controller
    {
        private readonly AppDbContext _context;

        public ReservationsController(AppDbContext context)
        {
            _context = context;
        }

        // ==========================================
        // LIST ALL RESERVATIONS
        // ==========================================
        public async Task<IActionResult> Index()
        {
            var list = await _context.Reservations
                .Include(r => r.Book)             // Load related Book
                .Include(r => r.User)             // Load related User
                .OrderBy(r => r.BookId)           // Sort by Book
                .ThenBy(r => r.QueuePosition)     // Then by queue position
                .ToListAsync();

            return View(list);
        }

        // ==========================================
        // MARK RESERVATION AS READY
        // Sends notification to user
        // ==========================================
        public async Task<IActionResult> MakeReady(int id)
        {
            var res = await _context.Reservations.FindAsync(id);

            if (res == null)
                return NotFound();

            res.Status = "Ready";

            // Add notification for user
            _context.Notifications.Add(new Notification
            {
                UserId = res.UserId,
                Title = "Book Ready",
                Message = $"Your reserved book (ID: {res.BookId}) is now ready!",
                Date = DateTime.Now,
                IsRead = false
            });

            await _context.SaveChangesAsync();

            TempData["Success"] = "Reservation marked as READY.";
            return RedirectToAction(nameof(Index));
        }

        // ==========================================
        // CANCEL RESERVATION
        // ==========================================
        public async Task<IActionResult> Cancel(int id)
        {
            var res = await _context.Reservations.FindAsync(id);

            if (res == null)
                return NotFound();

            res.Status = "Cancelled";

            await _context.SaveChangesAsync();

            TempData["Success"] = "Reservation cancelled.";
            return RedirectToAction(nameof(Index));
        }

        // ==========================================
        // DELETE RESERVATION
        // ==========================================
        public async Task<IActionResult> Delete(int id)
        {
            var res = await _context.Reservations.FindAsync(id);

            if (res == null)
                return NotFound();

            _context.Reservations.Remove(res);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Reservation deleted.";
            return RedirectToAction(nameof(Index));
        }

        // ==========================================
        // MOVE UP IN QUEUE (QueuePosition - 1)
        // ==========================================
        public async Task<IActionResult> MoveUp(int id)
        {
            var res = await _context.Reservations.FindAsync(id);

            if (res == null)
                return NotFound();

            if (res.QueuePosition <= 1)
            {
                TempData["Error"] = "Already at top.";
                return RedirectToAction(nameof(Index));
            }

            // Get reservation above current one
            var above = await _context.Reservations
                .FirstOrDefaultAsync(r =>
                        r.BookId == res.BookId &&
                        r.QueuePosition == res.QueuePosition - 1);

            if (above != null)
                above.QueuePosition++;

            res.QueuePosition--;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Moved up.";
            return RedirectToAction(nameof(Index));
        }

        // ==========================================
        // MOVE DOWN IN QUEUE (QueuePosition + 1)
        // ==========================================
        public async Task<IActionResult> MoveDown(int id)
        {
            var res = await _context.Reservations.FindAsync(id);

            if (res == null)
                return NotFound();

            // Get reservation below current one
            var below = await _context.Reservations
                .FirstOrDefaultAsync(r =>
                        r.BookId == res.BookId &&
                        r.QueuePosition == res.QueuePosition + 1);

            if (below != null)
                below.QueuePosition--;

            res.QueuePosition++;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Moved down.";
            return RedirectToAction(nameof(Index));
        }
    }
}
