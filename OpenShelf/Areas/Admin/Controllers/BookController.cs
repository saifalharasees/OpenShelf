using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using OpenShelf.Data;
using OpenShelf.Models;

namespace OpenShelf.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,Librarian")]
    public class BookController : Controller
    {
        private readonly AppDbContext _context;

        public BookController(AppDbContext context)
        {
            _context = context;
        }

        // ==========================================
        // LIST ALL BOOKS
        // ==========================================
        public async Task<IActionResult> Index()
        {
            var books = await _context.Books
                .Include(b => b.Category)   // Load related category
                .ToListAsync();

            return View(books);
        }

        // ==========================================
        // CREATE BOOK (GET)
        // Displays the book creation form
        // ==========================================
        public IActionResult Create()
        {
            ViewBag.CategoryId = new SelectList(_context.Categories, "CategoryId", "Name");
            return View();
        }

        // ==========================================
        // CREATE BOOK (POST)
        // Saves a new book to the database
        // ==========================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Book book)
        {
            // Remove navigation properties from model validation
            ModelState.Remove("Category");
            ModelState.Remove("BorrowingRecords");
            ModelState.Remove("Reservations");
            ModelState.Remove("Reviews");
            ModelState.Remove("ActivityLogs");

            if (!ModelState.IsValid)
            {
                // Reload category dropdown when validation fails
                ViewBag.CategoryId = new SelectList(_context.Categories, "CategoryId", "Name", book.CategoryId);
                return View(book);
            }

            _context.Books.Add(book);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        // ==========================================
        // EDIT BOOK (GET)
        // Loads book data into form for editing
        // ==========================================
        public IActionResult Edit(int id)
        {
            var book = _context.Books.Find(id);
            if (book == null)
                return NotFound();

            ViewBag.CategoryId = new SelectList(_context.Categories, "CategoryId", "Name", book.CategoryId);
            return View(book);
        }

        // ==========================================
        // EDIT BOOK (POST)
        // Updates existing book record
        // ==========================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Book book)
        {
            // Remove navigation properties from model validation
            ModelState.Remove("Category");
            ModelState.Remove("BorrowingRecords");
            ModelState.Remove("Reservations");
            ModelState.Remove("Reviews");
            ModelState.Remove("ActivityLogs");

            if (!ModelState.IsValid)
            {
                ViewBag.CategoryId = new SelectList(_context.Categories, "CategoryId", "Name", book.CategoryId);
                return View(book);
            }

            _context.Books.Update(book);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        // ==========================================
        // DELETE BOOK (GET)
        // Shows confirmation page before deleting a book
        // ==========================================
        public IActionResult Delete(int id)
        {
            var book = _context.Books
                .Include(b => b.Category)      // Include category for display
                .FirstOrDefault(b => b.BookId == id);

            if (book == null)
                return NotFound();

            return View(book);
        }

        // ==========================================
        // DELETE BOOK (POST)
        // Deletes the book after confirmation
        // ==========================================
        [HttpPost, ActionName("DeleteConfirmed")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var book = _context.Books.Find(id);
            if (book == null)
                return NotFound();

            _context.Books.Remove(book);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }
    }
}
