using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using OpenShelf.ViewModels.Account;

namespace OpenShelf.Areas.Account.Controllers
{
    [Area("Account")]
    public class AccountController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public AccountController(
            UserManager<IdentityUser> userManager,
            SignInManager<IdentityUser> signInManager,
            RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
        }

        // ==========================================
        // LOGIN (GET)
        // ==========================================
        [HttpGet]
        public IActionResult Login()
        {
            return View(new LoginVM());
        }

        // ==========================================
        // LOGIN (POST)
        // ==========================================
        [HttpPost]
        public async Task<IActionResult> Login(LoginVM model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // Find user by email
            var user = await _userManager.FindByEmailAsync(model.Email);

            if (user == null)
            {
                ModelState.AddModelError("", "Invalid email or password");
                return View(model);
            }

            // Sign in using the Username (not the email directly)
            var result = await _signInManager.PasswordSignInAsync(
                user.UserName,
                model.Password,
                model.RememberMe,
                false);

            if (!result.Succeeded)
            {
                ModelState.AddModelError("", "Invalid email or password");
                return View(model);
            }

            // Optional: Redirect users based on role
            // if (await _userManager.IsInRoleAsync(user, "Admin") || 
            //     await _userManager.IsInRoleAsync(user, "Librarian"))
            // {
            //     return RedirectToAction("Index", "Home", new { area = "Admin" });
            // }

            return RedirectToAction("Index", "Home", new { area = "" });
        }

        // ==========================================
        // REGISTER (GET)
        // ==========================================
        [HttpGet]
        public IActionResult Register()
        {
            return View(new RegisterVM());
        }

        // ==========================================
        // REGISTER (POST)
        // ==========================================
        [HttpPost]
        public async Task<IActionResult> Register(RegisterVM model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // Create a new Identity user
            var user = new IdentityUser
            {
                UserName = model.Email,  // You may use model.FullName if desired
                Email = model.Email
            };

            var result = await _userManager.CreateAsync(user, model.Password);

            if (result.Succeeded)
            {
                // Assign default "User" role if it exists
                if (await _roleManager.RoleExistsAsync("User"))
                {
                    await _userManager.AddToRoleAsync(user, "User");
                }

                // Automatically sign in after registration
                await _signInManager.SignInAsync(user, false);
                return RedirectToAction("Index", "Home", new { area = "" });
            }

            // Display all identity errors
            foreach (var error in result.Errors)
                ModelState.AddModelError("", error.Description);

            return View(model);
        }

        // ==========================================
        // LOGOUT
        // ==========================================
        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home", new { area = "" });
        }

        // ==========================================
        // CREATE ADMIN (Run once to generate admin)
        // ==========================================
        public async Task<IActionResult> CreateAdmin()
        {
            // Create roles if they do not exist
            if (!await _roleManager.RoleExistsAsync("Admin"))
                await _roleManager.CreateAsync(new IdentityRole("Admin"));

            if (!await _roleManager.RoleExistsAsync("User"))
                await _roleManager.CreateAsync(new IdentityRole("User"));

            // Create admin account
            var admin = new IdentityUser
            {
                UserName = "admin@example.com",
                Email = "admin@example.com"
            };

            var result = await _userManager.CreateAsync(admin, "Admin123!");

            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(admin, "Admin");
                return Content("Admin account created successfully");
            }

            return Content("Failed to create admin: " +
                string.Join(" | ", result.Errors.Select(e => e.Description)));
        }
    }
}
