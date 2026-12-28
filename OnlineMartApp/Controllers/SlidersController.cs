using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PowerGridApp.Dal;
using PowerGridApp.Components;
using SixLabors.ImageSharp;
using System.IO;
using Microsoft.AspNetCore.Authorization;

namespace PowerGridApp.Controllers
{
    // Managing landing page visual assets is restricted to Admin personnel
    [Authorize(Roles = "Admin")]
    public class SlidersController : Controller
    {
        private readonly PowerGridIdtyDbContext _context;
        private readonly IWebHostEnvironment _env;

        public SlidersController(PowerGridIdtyDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // GET: Sliders
        // View the list of active landing page banners
        public async Task<IActionResult> Index()
        {
            return View(await _context.sliders.ToListAsync());
        }

        // GET: Sliders/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var slider = await _context.sliders
                .FirstOrDefaultAsync(m => m.Id == id);

            if (slider == null) return NotFound();

            return View(slider);
        }

        // GET: Sliders/Create
        public IActionResult Create() => View();

        // POST: Sliders/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Title,File")] Slider slider)
        {
            // 1. Basic File Existence Validation
            if (slider.File == null || slider.File.Length == 0)
            {
                ModelState.AddModelError("File", "Image file is required for slider provisioning.");
                return View(slider);
            }

            // 2. Format and Size Validation
            var allowedTypes = new[] { "image/jpeg", "image/png", "image/gif" };
            if (!allowedTypes.Contains(slider.File.ContentType))
            {
                ModelState.AddModelError("File", "Invalid format. System supports JPG, PNG, and GIF.");
                return View(slider);
            }

            if (slider.File.Length > 1 * 1024 * 1024) // 1MB Limit
            {
                ModelState.AddModelError("File", "Payload exceeds 1MB threshold.");
                return View(slider);
            }

            // 3. ImageSharp Dimension Validation for High-Resolution Display
            using var imgStream = slider.File.OpenReadStream();
            var imgInfo = Image.Identify(imgStream);

            if (imgInfo == null || imgInfo.Width < 1200 || imgInfo.Height < 300)
            {
                ModelState.AddModelError("File", "Low resolution detected. Minimum requirement: 1200x300 pixels.");
                return View(slider);
            }

            // 4. File System Synchronization
            var uploads = Path.Combine(_env.WebRootPath, "uploads/sliderimages");
            if (!Directory.Exists(uploads))
            {
                Directory.CreateDirectory(uploads);
            }

            var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(slider.File.FileName);
            var filePath = Path.Combine(uploads, uniqueFileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await slider.File.CopyToAsync(stream);
            }

            // 5. Map Metadata to Data Model
            slider.FilePath = "/uploads/sliderimages/" + uniqueFileName;
            slider.Width = imgInfo.Width;
            slider.Height = imgInfo.Height;
            slider.Size = slider.File.Length;

            if (ModelState.IsValid)
            {
                _context.Add(slider);
                await _context.SaveChangesAsync();
                TempData["Message"] = "Landing page asset successfully synchronized.";
                return RedirectToAction(nameof(Index));
            }
            return View(slider);
        }

        // GET: Sliders/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var slider = await _context.sliders.FindAsync(id);
            if (slider == null) return NotFound();

            return View(slider);
        }

        // POST: Sliders/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,FilePath,Width,Height,Size")] Slider slider)
        {
            if (id != slider.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(slider);
                    await _context.SaveChangesAsync();
                    TempData["Message"] = "Slider configuration updated successfully.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SliderExists(slider.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(slider);
        }

        // GET: Sliders/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var slider = await _context.sliders
                .FirstOrDefaultAsync(m => m.Id == id);
            if (slider == null) return NotFound();

            return View(slider);
        }

        // POST: Sliders/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var slider = await _context.sliders.FindAsync(id);
            if (slider != null)
            {
                _context.sliders.Remove(slider);
                await _context.SaveChangesAsync();
                TempData["Message"] = "Slider asset purged from system.";
            }

            return RedirectToAction(nameof(Index));
        }

        private bool SliderExists(int id)
        {
            return _context.sliders.Any(e => e.Id == id);
        }
    }
}