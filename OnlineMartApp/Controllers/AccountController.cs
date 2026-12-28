using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using PowerGridApp.Components;
using PowerGridApp.Components.ViewModels;
using PowerGridApp.Filters;
using PowerGridApp.Dal; // Ensure this matches your DbContext namespace
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Components.Web.Virtualization;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.Blazor;

namespace PowerGridApp.Controllers
{
    public class AccountController : Controller
    {
        private readonly SignInManager<Users> signInManager;
        private readonly UserManager<Users> userManager;
        private readonly RoleManager<IdentityRole> roleManager;
        private readonly PowerGridIdtyDbContext _context; // ADDED THIS
        private readonly ILogger<AccountController> _logger;

        public AccountController(SignInManager<Users> signInManager,
                                 UserManager<Users> userManager,
                                 RoleManager<IdentityRole> roleManager,
                                 PowerGridIdtyDbContext context, // INJECTED THIS
                                 ILogger<AccountController> logger)
        {
            this.signInManager = signInManager;
            this.userManager = userManager;
            this.roleManager = roleManager;
            _context = context; // INITIALIZED THIS
            _logger = logger;
            _logger.LogInformation("AccountController initialized.");
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            //Comparer hashed password
            //generate authentication cookie
            //Place user in logged in state
            var result = await signInManager.PasswordSignInAsync(model.Email, model.Password, model.RememberMe, lockoutOnFailure: false);

            if (result.Succeeded)
            {
                var user = await userManager.FindByEmailAsync(model.Email);
                if (user == null)
                {
                    //Delete authentication cookie
                    await signInManager.SignOutAsync();
                    //its MVC's method to show form validation errors
                    ModelState.AddModelError(string.Empty, "Invalid Login Attempt.");
                    return View(model);
                }

                if (!user.IsActive)
                {
                    await signInManager.SignOutAsync();
                    ModelState.AddModelError(string.Empty, "Your account is currently inactive. Please contact the Admin for verification.");
                    return View(model);
                }

                var roles = await userManager.GetRolesAsync(user);

                if (roles.Contains("Admin")) return RedirectToAction("Index", "Admin");
                if (roles.Contains("MeterReader")) return RedirectToAction("Index", "Reading");
                if (roles.Contains("BillingOfficer")) return RedirectToAction("Index", "Billing");
                if (roles.Contains("ServiceEngineer")) return RedirectToAction("Index", "Outage");
                if (roles.Contains("Customer")) return RedirectToAction("Index", "Customer");

                return RedirectToAction("Index", "Home");
            }

            ModelState.AddModelError(string.Empty, "Invalid login credentials.");
            return View(model);
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        //this is an action filter which execute before entering inside action .no need of modelstate.isvalid checking.  if state invalid then view is returned without entering inside Action
        [ValidateModel]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                // 1. Create the Identity User (Security Table)
                var user = new Users
                {
                    FullName = model.Name,
                    UserName = model.Email,
                    Email = model.Email,
                    IsActive = false // Locked until Admin verifies the physical address
                };

                //Password hashed & user stored securely in DB
                var result = await userManager.CreateAsync(user, model.Password);

                if (result.Succeeded)
                {
                    // 2. Assign the Customer Role
                    if (!await roleManager.RoleExistsAsync("Customer"))
                    {
                        await roleManager.CreateAsync(new IdentityRole("Customer"));
                    }
                    await userManager.AddToRoleAsync(user, "Customer");

                    // 3. Create the Consumer Profile (Business Table)
                    var consumerProfile = new Consumer
                    {
                        Name = model.Name,
                        EmailAddress = model.Email,
                        PhoneNo = model.PhoneNo,
                        HouseNo = model.HouseNo,
                        AddressLine1 = model.AddressLine1,
                        District = model.District,
                        State = model.State,
                        Country = model.Country,
                        PostalCode = model.PostalCode
                    };

                    try
                    {
                        _context.Consumers.Add(consumerProfile);
                        await _context.SaveChangesAsync();

                        TempData["Message"] = "NODE_ESTABLISHED: Profile created. Pending administrative activation.";
                        _logger.LogInformation("New node provisioned for {Email}", model.Email);

                        return RedirectToAction("Login", "Account");
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Failed to save consumer profile for {Email}", model.Email);
                        ModelState.AddModelError("", "Identity created but profile link failed. ");
                    }
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }

            return View(model);
        }

        [HttpGet]
        public IActionResult VerifyEmail()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> VerifyEmail(VerifyEmailViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await userManager.FindByEmailAsync(model.Email);
            if (user == null)
            {
                ModelState.AddModelError("", "Grid Node identity not found.");
                return View(model);
            }

            // Use user.Email specifically to avoid confusion
            return RedirectToAction("ChangePassword", new { email = user.Email });
        }

        [HttpGet]
        public IActionResult ChangePassword(string email)
        {
            if (string.IsNullOrEmpty(email)) return RedirectToAction("VerifyEmail");
            return View(new ChangePasswordViewModel { Email = email });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            // Use FindByEmail to match step 1
            var user = await userManager.FindByEmailAsync(model.Email);
            if (user == null) return NotFound();

            // Forcefully reset the password stamp
            var removeResult = await userManager.RemovePasswordAsync(user);
            if (removeResult.Succeeded)
            {
                var addResult = await userManager.AddPasswordAsync(user, model.NewPassword);
                if (addResult.Succeeded)
                {
                    TempData["Message"] = "Access Key updated successfully. Re-authorization required.";
                    return RedirectToAction("Login");
                }
            }

            ModelState.AddModelError("", "Security protocol failed to update the key.");
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }
    }
}