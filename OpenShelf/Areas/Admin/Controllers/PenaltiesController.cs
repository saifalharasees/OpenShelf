using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OpenShelf.Data;
using OpenShelf.Models;

namespace OpenShelf.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,Librarian")]
    public class PenaltiesController : Controller
    {
        private readonly AppDbContext _context;

        public PenaltiesController(AppDbContext context)
        {
            _context = context;
        }

        // ==========================================
        // LIST ALL PENALTIES
        // ==========================================
        public async Task<IActionResult> Index()
        {
            var list = await _context.Penalties
                .Include(p => p.BorrowingRecord)
                    .ThenInclude(br => br.Book)   // Load related book
                .Include(p => p.User)             // Load related user
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();

            return View(list);
        }

        // ==========================================
        // PENALTY DETAILS
        // ==========================================
        public async Task<IActionResult> Details(int id)
        {
            var penalty = await _context.Penalties
                .Include(p => p.BorrowingRecord)
                    .ThenInclude(br => br.Book)
                .Include(p => p.User)
                .FirstOrDefaultAsync(p => p.PenaltyId == id);

            if (penalty == null)
                return NotFound();

            return View(penalty);
        }

        // ==========================================
        // DELETE PENALTY (POST)
        // ==========================================
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var penalty = await _context.Penalties.FindAsync(id);

            if (penalty == null)
                return NotFound();

            _context.Penalties.Remove(penalty);

            // Log deletion activity (optional)
            _context.ActivityLogs.Add(new ActivityLog
            {
                UserId = penalty.UserId,
                BookId = penalty.BorrowingRecordId, // Linked record
                Action = "Penalty Deleted",
                Date = DateTime.Now
            });

            await _context.SaveChangesAsync();

            TempData["Success"] = "Penalty deleted successfully.";

            return RedirectToAction(nameof(Index));
        }
    }
}
