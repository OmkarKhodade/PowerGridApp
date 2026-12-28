using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PowerGridApp.Dal;
using PowerGridApp.Components;

namespace PowerGridApp.Controllers
{
    // Access is granted to verified grid users and technical staff
    [Authorize(Roles = "Admin, Customer, ServiceEngineer")]
    public class OutageController : Controller
    {
        private readonly PowerGridIdtyDbContext _context;

        public OutageController(PowerGridIdtyDbContext context)
        {
            _context = context;
        }

        // GET: Outage/Index
        public async Task<IActionResult> Index()
        {
            // Personnel (Admin/Engineers) can oversee all active grid failures
            if (User.IsInRole("Admin") || User.IsInRole("ServiceEngineer"))
            {
                return View(await _context.Outages.Include(o => o.Consumer).ToListAsync());
            }

            // Consumers are limited to viewing outages linked to their service profile
            var userEmail = User.Identity?.Name;
            var myOutages = await _context.Outages
                .Include(o => o.Consumer)
                .Where(o => o.Consumer.EmailAddress == userEmail)
                .ToListAsync();

            return View(myOutages);
        }

        // GET: Outage/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var outage = await _context.Outages
                .Include(o => o.Consumer)
                .FirstOrDefaultAsync(m => m.OutageId == id.Value);

            if (outage == null) return NotFound();

            // Security check: Consumers cannot view outages of other accounts
            if (User.IsInRole("Customer") && outage.Consumer?.EmailAddress != User.Identity?.Name)
            {
                return Forbid();
            }

            return View(outage);
        }

        // GET: Outage/Create
        // Primary entry point for Customers to report power failures
        [HttpGet]
        public IActionResult Create()
        {
            if (User.IsInRole("Admin"))
            {
                ViewBag.ConsumerId = new SelectList(_context.Consumers, "ConsumerId", "Name");
            }
            else
            {
                var userEmail = User.Identity?.Name;
                var consumer = _context.Consumers.FirstOrDefault(c => c.EmailAddress == userEmail);

                if (consumer != null)
                {
                    ViewBag.ConsumerId = new SelectList(new[] { consumer }, "ConsumerId", "Name", consumer.ConsumerId);
                }
                else
                {
                    ViewBag.ConsumerId = new SelectList(Enumerable.Empty<Consumer>(), "ConsumerId", "Name");
                    ModelState.AddModelError("", "Service profile not found. Unable to link report.");
                }
            }
            return View();
        }

        // POST: Outage/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Outage outage)
        {
            // Enforcement: Ensure Customers report outages as 'REPORTED' by default
            if (!User.IsInRole("Admin"))
            {
                var userEmail = User.Identity?.Name;
                var consumer = _context.Consumers.FirstOrDefault(c => c.EmailAddress == userEmail);

                if (consumer != null)
                {
                    outage.ConsumerId = consumer.ConsumerId;
                    outage.Status = OutageStatus.REPORTED;
                }
                else
                {
                    ModelState.AddModelError("", "Profile linkage failed.");
                }
            }

            if (ModelState.IsValid)
            {
                _context.Add(outage);
                await _context.SaveChangesAsync();
                TempData["Message"] = "Outage report successfully logged in the system.";
                return RedirectToAction(nameof(Index));
            }

            // Re-populate list on validation failure
            ViewBag.ConsumerId = new SelectList(_context.Consumers, "ConsumerId", "Name", outage.ConsumerId);
            return View(outage);
        }

        // GET: Outage/Edit/5
        // Authorized terminal for Service Engineers to update restoration status
        [Authorize(Roles = "Admin, ServiceEngineer")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var outage = await _context.Outages.FindAsync(id.Value);
            if (outage == null) return NotFound();

            ViewBag.ConsumerId = new SelectList(_context.Consumers, "ConsumerId", "Name", outage.ConsumerId);
            return View(outage);
        }

        // POST: Outage/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin, ServiceEngineer")]
        public async Task<IActionResult> Edit(int id, Outage outage)
        {
            if (id != outage.OutageId) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(outage);
                await _context.SaveChangesAsync();
                TempData["Message"] = "Grid restoration status updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            ViewBag.ConsumerId = new SelectList(_context.Consumers, "ConsumerId", "Name", outage.ConsumerId);
            return View(outage);
        }

        // GET: Outage/Delete/5
        // Interface for removing incident logs from the grid repository
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var outage = await _context.Outages
                .Include(o => o.Consumer)
                .FirstOrDefaultAsync(m => m.OutageId == id.Value);

            if (outage == null) return NotFound();

            return View(outage);
        }

        // POST: Outage/Delete/5
        // Terminal for purging outage records from the database
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var outage = await _context.Outages.FindAsync(id);
            if (outage != null)
            {
                _context.Outages.Remove(outage);
                await _context.SaveChangesAsync();
                TempData["Message"] = "INCIDENT PURGED: Grid outage record successfully removed.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}