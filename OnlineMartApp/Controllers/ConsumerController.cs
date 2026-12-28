using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PowerGridApp.Components;
using PowerGridApp.Interfaces;

namespace PowerGridApp.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ConsumerController : Controller
    {
        private readonly IConsumerRepository _repo;
        private readonly ILogger<ConsumerController> _logger;

        public ConsumerController(IConsumerRepository repo, ILogger<ConsumerController> logger)
        {
            _repo = repo;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            var consumers = await _repo.GetAllAsync();
            return View(consumers);
        }

        public async Task<IActionResult> Details(int? id)
        {
            var consumer = await _repo.GetByIdAsync(id);
            if (consumer == null) return NotFound();
            return View(consumer);
        }

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ConsumerId,Name,ContactNo,EmailAddress,HouseNo,AddressLine1,District,PostalCode")] Consumer consumer)
        {
            if (ModelState.IsValid)
            {
                await _repo.AddAsync(consumer);
                await _repo.SaveAsync();
                TempData["Message"] = "Consumer created successfully.";
                return RedirectToAction(nameof(Index));
            }
            return View(consumer);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            var consumer = await _repo.GetByIdAsync(id);
            if (consumer == null) return NotFound();
            return View(consumer);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ConsumerId,Name,HouseNo,AddressLine1,AddressLine2,District,State,Country,PostalCode,Landmark,PhoneNo,EmailAddress")] Consumer consumer)
        {
            if (id != consumer.ConsumerId) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    await _repo.UpdateAsync(consumer);
                    await _repo.SaveAsync();
                    TempData["Message"] = "Consumer profile updated.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_repo.Exists(consumer.ConsumerId)) return NotFound();
                    else throw;
                }
            }
            return View(consumer);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            var consumer = await _repo.GetByIdAsync(id);
            if (consumer == null) return NotFound();
            return View(consumer);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _repo.DeleteAsync(id);
            await _repo.SaveAsync();
            TempData["Message"] = "Consumer account deleted.";
            return RedirectToAction(nameof(Index));
        }
    }
}