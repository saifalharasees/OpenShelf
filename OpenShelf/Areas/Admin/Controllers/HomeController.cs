using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OpenShelf.Data;
using OpenShelf.ViewModels;

namespace OpenShelf.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,Librarian")]
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public HomeController(AppDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // ==========================================
        // DASHBOARD (GET)
        // Loads all dashboard statistics + recent activity
        // ==========================================
        public IActionResult Index()
        {
            DashboardVM model = new DashboardVM
            {
                // Basic statistics
                TotalBooks = _context.Books.Count(),
                TotalCategories = _context.Categories.Count(),
                TotalUsers = _userManager.Users.Count(),
                BorrowedBooks = _context.BorrowingRecords.Count(b => !b.IsReturned),
                LateBooks = _context.BorrowingRecords.Count(b =>
                                !b.IsReturned && b.DueDate < DateTime.Now),

                // Last 5 borrow operations
                LastBorrowings = _context.BorrowingRecords
                    .Include(b => b.User)
                    .Include(b => b.Book)
                    .OrderByDescending(b => b.BorrowDate)
                    .Take(5)
                    .ToList(),

                // Last 5 penalties (including user + book info)
                LastPenalties = _context.Penalties
                    .Include(p => p.User)
                    .Include(p => p.BorrowingRecord)
                        .ThenInclude(br => br.Book)
                    .OrderByDescending(p => p.CreatedAt)
                    .Take(5)
                    .ToList()
            };

            return View(model);
        }
    }
}
