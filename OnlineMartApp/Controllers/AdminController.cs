using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PowerGridApp.Interfaces; // Use the interface namespace

namespace PowerGridApp.Controllers
{
    //[Authorize(Roles = "Admin, MeterReader, ServiceEngineer")]
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly IAdminRepository _adminRepo;

        // Controller now only depends on the Interface
        public AdminController(IAdminRepository adminRepo)
        {
            _adminRepo = adminRepo;
        }

        // GET: Admin/Index
        public async Task<IActionResult> Index()
        {
            // Aggregating real-time grid telemetry via Repository
            ViewBag.TotalConsumers = await _adminRepo.GetTotalConsumersCountAsync();
            ViewBag.ActiveMeters = await _adminRepo.GetActiveMetersCountAsync();
            ViewBag.PendingBills = await _adminRepo.GetPendingBillsCountAsync();
            ViewBag.ActiveOutages = await _adminRepo.GetActiveOutagesCountAsync();

            // Calculating total revenue via Repository
            ViewBag.TotalRevenue = await _adminRepo.GetTotalRevenueAsync();

            return View();
        }
    }
}