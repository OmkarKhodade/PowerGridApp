using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PowerGridApp.Components;
using PowerGridApp.Dal;

namespace PowerGridApp.Controllers
{
    [Authorize(Roles = "Admin, MeterReader, Customer")]
    public class ReadingController : Controller
    {
        private readonly PowerGridIdtyDbContext _context;

        public ReadingController(PowerGridIdtyDbContext context)
        {
            _context = context;
        }

        // GET: Reading/Index
        public async Task<IActionResult> Index()
        {
            if (User.IsInRole("Admin") || User.IsInRole("MeterReader"))
            {
                return View(await _context.MeterReadings
                    .Include(r => r.Meter)
                    .ThenInclude(m => m.Consumer)
                    .ToListAsync());
            }

            var userEmail = User.Identity?.Name;
            var readings = await _context.MeterReadings
                .Include(r => r.Meter)
                .ThenInclude(m => m.Consumer)
                .Where(r => r.Meter.Consumer.EmailAddress == userEmail)
                .ToListAsync();

            return View(readings);
        }

        // GET: Reading/Details/5 - ADDED THIS TO FIX 404
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var reading = await _context.MeterReadings
                .Include(r => r.Meter)
                .ThenInclude(m => m.Consumer)
                .FirstOrDefaultAsync(m => m.ReadingId == id);

            if (reading == null) return NotFound();

            return View(reading);
        }

        // GET: Reading/Create
        [Authorize(Roles = "Admin, MeterReader")]
        public IActionResult Create()
        {
            PopulateMetersDropDownList();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin, MeterReader")]
        public async Task<IActionResult> Create(MeterReading reading)
        {
            if (ModelState.IsValid)
            {
                _context.Add(reading);
                await _context.SaveChangesAsync();
                TempData["Message"] = "Consumption units successfully synchronized.";
                return RedirectToAction(nameof(Index));
            }
            PopulateMetersDropDownList(reading.MeterId);
            return View(reading);
        }

        // GET: Reading/Edit/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var reading = await _context.MeterReadings.FindAsync(id);
            if (reading == null) return NotFound();

            PopulateMetersDropDownList(reading.MeterId);
            return View(reading);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, MeterReading reading)
        {
            if (id != reading.ReadingId) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(reading);
                    await _context.SaveChangesAsync();
                    TempData["Message"] = "Consumption record successfully corrected.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ReadingExists(reading.ReadingId)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            PopulateMetersDropDownList(reading.MeterId);
            return View(reading);
        }

        // GET: Reading/Delete/5 - ADDED THIS TO FIX 404
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var reading = await _context.MeterReadings
                .Include(r => r.Meter)
                .ThenInclude(m => m.Consumer)
                .FirstOrDefaultAsync(m => m.ReadingId == id);

            if (reading == null) return NotFound();

            return View(reading);
        }

        // POST: Reading/Delete/5 - ADDED THIS TO FIX 404
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            // 1. Fetch the reading AND the Meter/Consumer info needed to find the bill
            var reading = await _context.MeterReadings
                .Include(r => r.Meter)
                .ThenInclude(m => m.Consumer)
                .FirstOrDefaultAsync(m => m.ReadingId == id);

            if (reading != null)
            {
                // 2. Locate the bill created for this specific consumer on this specific date
                // Note: We use .Date to compare only the day, not the exact hour/minute
                var associatedBill = await _context.Bills
                    .FirstOrDefaultAsync(b => b.ConsumerId == reading.Meter.ConsumerId
                                         && b.BillingDate.Date == reading.ReadingDate.Date);

                if (associatedBill != null)
                {
                    _context.Bills.Remove(associatedBill);
                }

                // 3. Now remove the telemetry reading itself
                _context.MeterReadings.Remove(reading);

                await _context.SaveChangesAsync();
                TempData["Message"] = "TELEMETRY PURGED: Reading and associated bill removed from ledger.";
            }

            return RedirectToAction(nameof(Index));
        }

        private void PopulateMetersDropDownList(object selectedMeter = null)
        {
            var metersQuery = _context.Meters
                .Include(m => m.Consumer)
                .Select(m => new {
                    m.MeterId,
                    Display = m.MeterNumber + " - " + m.Consumer.Name
                });
            ViewData["MeterId"] = new SelectList(metersQuery, "MeterId", "Display", selectedMeter);
        }

        private bool ReadingExists(int id)
        {
            return _context.MeterReadings.Any(e => e.ReadingId == id);
        }
    }
}