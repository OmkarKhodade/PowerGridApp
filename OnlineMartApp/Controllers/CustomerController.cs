using System.Security.Principal;
using Humanizer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using PowerGridApp.Components;
using PowerGridApp.Dal;

namespace PowerGridApp.Controllers
{
    // Restricts access to authenticated Consumers only 
    [Authorize(Roles = "Customer")]
    public class CustomerController : Controller
    {
        private readonly PowerGridIdtyDbContext _context;

        public CustomerController(PowerGridIdtyDbContext context)
        {
            _context = context;
        }

        // GET: Customer/Index
       // The landing hub for the consumer self-service portal 
        public IActionResult Index()
        {
            //Gets logged‑in user’s email from Identity system
 
             var email = User.Identity?.Name;
            //Fetches only the consumer record linked to the logged‑in email
            var consumer = _context.Consumers.FirstOrDefault(c => c.EmailAddress == email);

            //Sends customer name to view for personalization
            ViewBag.CustomerName = consumer?.Name ?? "Valued Consumer";

            return View();
        }

        // GET: Customer/MyProfile
        // Allows consumers to view and manage their service identity [cite: 40, 65]
        public async Task<IActionResult> MyProfile()
        {
            var email = User.Identity?.Name;

            // Retrieve the unique consumer record linked to the authenticated session
            var consumer = await _context.Consumers
                .FirstOrDefaultAsync(c => c.EmailAddress == email);

            if (consumer == null)
            {
                // Fallback for cases where an Identity user exists without a Consumer record
                return NotFound();
            }

            return View(consumer);
        }
    }
}