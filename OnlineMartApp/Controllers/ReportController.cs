using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PowerGridApp.Dal;
using PowerGridApp.Components;

namespace PowerGridApp.Controllers
{
    // High-level analytics accessible to grid staff and verified customers
    [Authorize(Roles = "Admin, MeterReader, BillingOfficer, ServiceEngineer, Customer")]
    public class ReportController : Controller
    {
        private readonly PowerGridIdtyDbContext _context;

        public ReportController(PowerGridIdtyDbContext context)
        {
            _context = context;
        }

        // GET: Report/Index
        // Displays the summary of all generated compliance and analytical reports
        public async Task<IActionResult> Index()
        {
            var reports = await _context.ComplianceReports
                .OrderByDescending(r => r.ReportDate)
                .ToListAsync();
            return View(reports);
        }

        // GET: Report/Details/5
        // Provides a deep dive into specific grid metrics (Revenue, Consumption, Remarks)
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var report = await _context.ComplianceReports.FindAsync(id.Value);

            if (report == null) return NotFound();

            return View(report);
        }

        // GET: Report/Create
        // Authorized action only for Admin to consolidate grid data into a report
        [Authorize(Roles = "Admin")]
        public IActionResult Create() => View();

        // POST: Report/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(ComplianceReport report)
        {
            if (ModelState.IsValid)
            {
                _context.Add(report);
                await _context.SaveChangesAsync();

                TempData["Message"] = "Regulatory compliance report successfully generated.";
                return RedirectToAction(nameof(Index));
            }
            return View(report);
        }

        // GET: Report/Edit/5
        // Interface for Admins to refine report remarks or audit data
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var report = await _context.ComplianceReports.FindAsync(id.Value);

            if (report == null) return NotFound();

            return View(report);
        }

        // POST: Report/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, ComplianceReport report)
        {
            if (id != report.ReportId) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(report);
                await _context.SaveChangesAsync();
                TempData["Message"] = "Compliance report successfully updated.";
                return RedirectToAction(nameof(Index));
            }
            return View(report);
        }

        // POST: Report/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var report = await _context.ComplianceReports.FindAsync(id);
            if (report != null)
            {
                _context.ComplianceReports.Remove(report);
                await _context.SaveChangesAsync();
                TempData["Message"] = "Report purged from system history.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}