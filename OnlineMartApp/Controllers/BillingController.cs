using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PowerGridApp.Components;
using PowerGridApp.Dal;

namespace PowerGridApp.Controllers
{
   // Access restricted to roles responsible for financial grid operations [cite: 54, 105]
    [Authorize(Roles = "Admin, BillingOfficer, Customer")]
    public class BillingController : Controller
    {
        private readonly PowerGridIdtyDbContext _context;

        public BillingController(PowerGridIdtyDbContext context)
        {
            _context = context;
        }

        // GET: Billing/Index
        // Displays master list for staff or personalized list for consumers [cite: 110]
        public async Task<IActionResult> Index()
        {
            // Admins and Billing Officers oversee all billing records [cite: 54, 105]
            if (User.IsInRole("Admin") || User.IsInRole("BillingOfficer"))
            {
                return View(await _context.Bills.Include(b => b.Consumer).ToListAsync());
            }

            // Consumers can only view their own billing history [cite: 41, 188]
            var userEmail = User.Identity?.Name;
            var bills = await _context.Bills
                .Include(b => b.Consumer)
                .Where(b => b.Consumer.EmailAddress == userEmail)
                .ToListAsync();

            return View(bills);
        }

        // AJAX API: Used during bill creation to fetch telemetry data [cite: 107]
        [HttpGet]
        public async Task<JsonResult> GetLatestReading(int consumerId)
        {
            var latestReading = await _context.MeterReadings
                .Include(r => r.Meter)
                .Where(r => r.Meter.ConsumerId == consumerId)
                .OrderByDescending(r => r.ReadingDate)
                .Select(r => r.UnitsConsumed)
                .FirstOrDefaultAsync();

            return Json(latestReading);
        }

        // GET: Billing/Create
        // Entry point for Billing Officers to initiate a new invoice [cite: 107]
        [Authorize(Roles = "Admin, BillingOfficer")]
        public IActionResult Create()
        {
            ViewBag.ConsumerId = new SelectList(_context.Consumers, "ConsumerId", "Name");
            return View();
        }

        // POST: Billing/Create
        // Logic to calculate totals and commit bill to registry [cite: 107, 120]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin, BillingOfficer")]
        public async Task<IActionResult> Create(Bill bill)
        {
            if (ModelState.IsValid)
            {
                // Auto-calculation based on commercial rate (0.15) 
                bill.TotalAmount = Math.Round(bill.UnitsConsumed * 0.15m, 2);
                bill.PaymentStatus = PaymentStatus.PENDING; // Defaults to PENDING upon creation [cite: 121, 187]

                _context.Add(bill);
                await _context.SaveChangesAsync();
                TempData["Message"] = "System successfully generated invoice for consumer.";
                return RedirectToAction(nameof(Index));
            }
            ViewBag.ConsumerId = new SelectList(_context.Consumers, "ConsumerId", "Name", bill.ConsumerId);
            return View(bill);
        }

        // GET: Billing/Invoice/5
        // Professional invoice view for printing or digital review [cite: 41, 114]
        public async Task<IActionResult> Invoice(int? id)
        {
            if (id == null) return NotFound();

            var bill = await _context.Bills
                .Include(b => b.Consumer)
                .FirstOrDefaultAsync(m => m.BillId == id);

            if (bill == null) return NotFound();

            // Security: Ensure users cannot view invoices belonging to other consumers
            if (!User.IsInRole("Admin") && !User.IsInRole("BillingOfficer") && bill.Consumer?.EmailAddress != User.Identity?.Name)
            {
                return Forbid();
            }

            return View(bill);
        }

        // POST: ProcessPayment
        // Authorized action to transition a bill from PENDING to PAID [cite: 109, 121, 187]
        [Authorize(Roles = "Admin, BillingOfficer")]
        public async Task<IActionResult> ProcessPayment(int id)
        {
            var bill = await _context.Bills.FindAsync(id);
            if (bill != null)
            {
                bill.PaymentStatus = PaymentStatus.PAID; // Update payment status [cite: 109, 121, 187]
                _context.Update(bill);
                await _context.SaveChangesAsync();
                TempData["Message"] = "Payment status successfully updated to PAID.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}