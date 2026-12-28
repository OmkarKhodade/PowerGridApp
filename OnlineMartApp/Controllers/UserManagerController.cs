using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PowerGridApp.Dal;
using Microsoft.AspNetCore.Identity;
using PowerGridApp.Components;
using PowerGridApp.Components.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace PowerGridApp.Controllers
{
    // Access to user security and staff provisioning is strictly for Administrators
    [Authorize(Roles = "Admin")]
    public class UserManagerController : Controller
    {
        private readonly SignInManager<Users> signInManager;
        private readonly UserManager<Users> userManager;
        private readonly RoleManager<IdentityRole> roleManager;
        private readonly PowerGridIdtyDbContext _context;

        public UserManagerController(PowerGridIdtyDbContext context,
                                    SignInManager<Users> signInManager,
                                    UserManager<Users> userManager,
                                    RoleManager<IdentityRole> roleManager)
        {
            _context = context;
            this.signInManager = signInManager;
            this.userManager = userManager;
            this.roleManager = roleManager;
        }

        // GET: UserManager/Index
        // Displays the global registry of all system users and their current status
        public async Task<IActionResult> Index()
        {
            return View(await _context.Users.ToListAsync());
        }

        // GET: UserManager/CreateEmployee
        // Terminal for the Admin to provision operational staff accounts
        [HttpGet]
        public IActionResult CreateEmployee()
        {
            // Operational roles defined for grid maintenance and billing
            ViewBag.Roles = new SelectList(new[] { "MeterReader", "BillingOfficer", "ServiceEngineer" });
            return View();
        }

        // POST: UserManager/CreateEmployee
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateEmployee(RegisterViewModel model, string selectedRole)
        {
            if (ModelState.IsValid)
            {
                var user = new Users
                {
                    FullName = model.Name,
                    UserName = model.Email,
                    Email = model.Email,
                    IsActive = true // Staff created by Admin are active by default
                };

                // Create user with secure password hashing
                var result = await userManager.CreateAsync(user, model.Password);

                if (result.Succeeded)
                {
                    // Map the user to their specific operational responsibility
                    await userManager.AddToRoleAsync(user, selectedRole);
                    TempData["Message"] = $"Staff member {model.Name} successfully provisioned as {selectedRole}.";
                    return RedirectToAction(nameof(Index));
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }

            // Fallback: Repopulate dropdown if validation fails
            ViewBag.Roles = new SelectList(new[] { "MeterReader", "BillingOfficer", "ServiceEngineer" });
            return View(model);
        }

        // POST: UserManager/ToggleStatus/5
        // Securely enables or revokes system access for any account
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(string id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            // Flip the IsActive bit to authorize or suspend the account
            user.IsActive = !user.IsActive;

            _context.Users.Update(user);
            await _context.SaveChangesAsync();

            TempData["Message"] = $"Authorization for {user.FullName} updated to {(user.IsActive ? "ACTIVE" : "REVOKED")}.";

            return RedirectToAction(nameof(Index));
        }
    }
}