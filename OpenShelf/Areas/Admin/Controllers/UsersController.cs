using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace OpenShelf.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class UsersController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public UsersController(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        // ==========================================
        // LIST USERS + SEARCH
        // ==========================================
        public async Task<IActionResult> Index(string? search)
        {
            // Retrieve all users except predefined admin accounts
            var users = await _userManager.Users
                .Where(u => u.Email != "admin@example.com")     // Exclude main admin
                .ToListAsync();

            // Exclude any additional fixed admin accounts
            users = users.Where(u => u.Email != "admin@admin.com").ToList();

            // Filter by search term
            if (!string.IsNullOrEmpty(search))
            {
                users = users
                    .Where(u =>
                        u.Email.Contains(search) ||
                        u.UserName.Contains(search))
                    .ToList();
            }

            return View(users);
        }

        // ==========================================
        // MANAGE USER ROLES (GET)
        // ==========================================
        public async Task<IActionResult> Manage(string id)
        {
            var user = await _userManager.FindByIdAsync(id);

            if (user == null)
                return NotFound();

            // Provide user info + all roles + user's existing roles
            ViewBag.User = user;
            ViewBag.Roles = _roleManager.Roles.ToList();
            ViewBag.UserRoles = await _userManager.GetRolesAsync(user);

            return View();
        }

        // ==========================================
        // ADD ROLE TO USER
        // ==========================================
        [HttpPost]
        public async Task<IActionResult> AddRole(string userId, string role)
        {
            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
                return NotFound();

            await _userManager.AddToRoleAsync(user, role);

            return RedirectToAction("Manage", new { id = userId });
        }

        // ==========================================
        // REMOVE ROLE FROM USER
        // ==========================================
        [HttpPost]
        public async Task<IActionResult> RemoveRole(string userId, string role)
        {
            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
                return NotFound();

            await _userManager.RemoveFromRoleAsync(user, role);

            return RedirectToAction("Manage", new { id = userId });
        }
    }
}
