using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OpenShelf.Data;
using OpenShelf.Models;
using System.Linq;

namespace OpenShelf.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,Librarian")]
    public class CategoryController : Controller
    {
        private readonly AppDbContext _context;

        public CategoryController(AppDbContext context)
        {
            _context = context;
        }

        // ==========================================
        // LIST ALL CATEGORIES
        // ==========================================
        public IActionResult Index()
        {
            var list = _context.Categories.ToList();
            return View(list);
        }

        // ==========================================
        // CREATE CATEGORY (GET)
        // Displays the category creation form
        // ==========================================
        public IActionResult Create()
        {
            return View();
        }

        // ==========================================
        // CREATE CATEGORY (POST)
        // Saves a new category
        // ==========================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Category category)
        {
            // Remove navigation property to avoid validation issues
            ModelState.Remove("Books");

            if (!ModelState.IsValid)
                return View(category);

            // Check duplicate category name
            if (_context.Categories.Any(c =>
                c.Name.ToLower().Trim() == category.Name.ToLower().Trim()))
            {
                ModelState.AddModelError("Name", "Category with this name already exists.");
                return View(category);
            }

            _context.Categories.Add(category);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        // ==========================================
        // EDIT CATEGORY (GET)
        // Load category for editing
        // ==========================================
        public IActionResult Edit(int id)
        {
            var category = _context.Categories.Find(id);

            if (category == null)
                return NotFound();

            return View(category);
        }

        // ==========================================
        // EDIT CATEGORY (POST)
        // Update an existing category
        // ==========================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Category category)
        {
            ModelState.Remove("Books");

            if (!ModelState.IsValid)
                return View(category);

            // Check if another category has the same name
            if (_context.Categories.Any(c =>
                    c.CategoryId != category.CategoryId &&
                    c.Name.ToLower().Trim() == category.Name.ToLower().Trim()))
            {
                ModelState.AddModelError("Name", "Another category with this name already exists.");
                return View(category);
            }

            _context.Categories.Update(category);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        // ==========================================
        // DELETE CATEGORY (GET)
        // Displays confirmation page for deleting a category
        // ==========================================
        public IActionResult Delete(int id)
        {
            var category = _context.Categories.Find(id);

            if (category == null)
                return NotFound();

            return View(category);
        }

        // ==========================================
        // DELETE CATEGORY (POST)
        // Deletes a category after validation
        // ==========================================
        [HttpPost, ActionName("DeleteConfirmed")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var category = _context.Categories.Find(id);

            if (category == null)
                return NotFound();

            // Prevent deleting a category linked to books
            var hasBooks = _context.Books.Any(b => b.CategoryId == id);

            if (hasBooks)
            {
                ModelState.AddModelError("", "Cannot delete category because books are linked to it.");
                return View("Delete", category);
            }

            _context.Categories.Remove(category);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }
    }
}
