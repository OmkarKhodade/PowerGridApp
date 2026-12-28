using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PowerGridApp.Components;
using PowerGridApp.Dal;

namespace PowerGridApp.Controllers
{
    // Authorized access for Consumers to pay and Billing staff to verify
    [Authorize(Roles = "Admin, BillingOfficer, Customer")]
    public class PaymentController : Controller
    {
        private readonly PowerGridIdtyDbContext _context;

        public PaymentController(PowerGridIdtyDbContext context)
        {
            _context = context;
        }

        // GET: Payment/Checkout
        // Entry point for the secure payment gateway
        public async Task<IActionResult> Checkout(int billId)
        {
            var bill = await _context.Bills
                .Include(b => b.Consumer)
                .FirstOrDefaultAsync(b => b.BillId == billId);

            if (bill == null) return NotFound();

            // Security: Prevent users from accessing checkout for bills they do not own
            if (User.IsInRole("Customer") && bill.Consumer?.EmailAddress != User.Identity?.Name)
            {
                return Forbid();
            }

            return View(bill);
        }

        // POST: Payment/ProcessPayment
        // Logic to commit financial transactions and update bill status
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ProcessPayment(int billId)
        {
            var bill = await _context.Bills
                .Include(b => b.Consumer)
                .FirstOrDefaultAsync(b => b.BillId == billId);

            if (bill == null) return NotFound();

            // Final security check before processing transaction
            if (User.IsInRole("Customer") && bill.Consumer?.EmailAddress != User.Identity?.Name)
            {
                return Forbid();
            }

            // 1. Initialize the Payment Audit Record
            var payment = new Payment
            {
                BillId = billId,
                AmountPaid = bill.TotalAmount,
                PaymentDate = DateTime.Now,
                TransactionStatus = "Success" // Standard status for the integrated dummy portal
            };

            // 2. Update Bill Lifecycle Status to PAID
            bill.PaymentStatus = PaymentStatus.PAID;

            _context.Payments.Add(payment);
            _context.Update(bill);
            await _context.SaveChangesAsync();

            // Visual feedback for the Corporate White UI
            TempData["Message"] = "Transaction processed. Payment successfully synchronized with the grid.";

            return RedirectToAction("Index", "Billing");
        }
    }
}