using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PowerGridApp.Dal;
using PowerGridApp.Components;

namespace PowerGridApp.Controllers
{
    // Access is granted to Grid Staff and verified Consumers
    [Authorize(Roles = "Admin, MeterReader, Customer")]
    public class MeterController : Controller
    {
        private readonly PowerGridIdtyDbContext _context;

        public MeterController(PowerGridIdtyDbContext context)
        {
            _context = context;
        }

        // GET: Meter/Index
        public async Task<IActionResult> Index()
        {
            // Admins and Meter Readers oversee the entire hardware registry for the grid
            if (User.IsInRole("Admin") || User.IsInRole("MeterReader"))
            {
                return View(await _context.Meters.Include(m => m.Consumer).ToListAsync());
            }

            // Customers are restricted to viewing their personal assigned meter hardware
            var userEmail = User.Identity?.Name;
            var myMeters = await _context.Meters
                .Include(m => m.Consumer)
                .Where(m => m.Consumer.EmailAddress == userEmail)
                .ToListAsync();

            return View(myMeters);
        }

        // GET: Meter/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var meter = await _context.Meters
                .Include(m => m.Consumer)
                .FirstOrDefaultAsync(m => m.MeterId == id.Value);

            if (meter == null) return NotFound();

            // Security check: Customers cannot access details of hardware they do not own
            if (User.IsInRole("Customer") && meter.Consumer?.EmailAddress != User.Identity?.Name)
            {
                return Forbid();
            }

            return View(meter);
        }

        // GET: Meter/Create
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            ViewBag.ConsumerId = new SelectList(_context.Consumers, "ConsumerId", "Name");
            return View();
        }

        // POST: Meter/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(Meter meter)
        {
            if (ModelState.IsValid)
            {
                _context.Add(meter);
                await _context.SaveChangesAsync();
                TempData["Message"] = "Hardware asset successfully deployed to grid.";
                return RedirectToAction(nameof(Index));
            }
            ViewBag.ConsumerId = new SelectList(_context.Consumers, "ConsumerId", "Name", meter.ConsumerId);
            return View(meter);
        }

        // GET: Meter/Edit/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var meter = await _context.Meters.FindAsync(id.Value);
            if (meter == null) return NotFound();

            ViewBag.ConsumerId = new SelectList(_context.Consumers, "ConsumerId", "Name", meter.ConsumerId);
            return View(meter);
        }

        // POST: Meter/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, Meter meter)
        {
            if (id != meter.MeterId) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(meter);
                await _context.SaveChangesAsync();
                TempData["Message"] = "Hardware configuration updated.";
                return RedirectToAction(nameof(Index));
            }
            ViewBag.ConsumerId = new SelectList(_context.Consumers, "ConsumerId", "Name", meter.ConsumerId);
            return View(meter);
        }

        // GET: Meter/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var meter = await _context.Meters
                .Include(m => m.Consumer)
                .FirstOrDefaultAsync(m => m.MeterId == id.Value);

            if (meter == null) return NotFound();

            return View(meter);
        }

        // POST: Meter/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var meter = await _context.Meters.FindAsync(id);
            if (meter != null)
            {
                _context.Meters.Remove(meter);
                await _context.SaveChangesAsync();
                TempData["Message"] = "Meter decommissioned from system.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}