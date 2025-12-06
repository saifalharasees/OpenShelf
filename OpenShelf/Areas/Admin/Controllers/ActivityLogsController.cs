using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OpenShelf.Data;
using Microsoft.AspNetCore.Authorization;

namespace OpenShelf.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,Librarian")]
    public class ActivityLogsController : Controller
    {
        private readonly AppDbContext _context;

        public ActivityLogsController(AppDbContext context)
        {
            _context = context;
        }

        // ==========================================
        // GET: Activity Logs List
        // Retrieves all logs with related Book and User data
        // ==========================================
        public async Task<IActionResult> Index()
        {
            var logs = await _context.ActivityLogs
                .Include(a => a.Book)     // Load related Book entity
                .Include(a => a.User)     // Load related User entity
                .OrderByDescending(a => a.Date) // Sort logs by date (newest first)
                .ToListAsync();

            return View(logs);
        }
    }
}
