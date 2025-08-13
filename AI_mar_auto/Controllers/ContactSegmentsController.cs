using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using AI_mar_auto.Data;
using AI_mar_auto.Models;

namespace AI_mar_auto.Controllers
{
    [Authorize]
    public class ContactSegmentsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<ContactSegmentsController> _logger;

        public ContactSegmentsController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            ILogger<ContactSegmentsController> logger)
        {
            _context = context;
            _userManager = userManager;
            _logger = logger;
        }

        // GET: ContactSegments
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);
            
            var segments = await _context.ContactSegments
                .Where(s => s.UserId == userId)
                .OrderByDescending(s => s.CreatedAt)
                .ToListAsync();

            return View(segments);
        }

        // GET: ContactSegments/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var userId = _userManager.GetUserId(User);
            var segment = await _context.ContactSegments
                .FirstOrDefaultAsync(s => s.Id == id && s.UserId == userId);

            if (segment == null) return NotFound();

            return View(segment);
        }

        // GET: ContactSegments/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: ContactSegments/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,Description,Criteria,IsActive")] ContactSegment segment)
        {
            var userId = _userManager.GetUserId(User);
            
            ModelState.Remove("UserId");
            ModelState.Remove("User");
            
            if (ModelState.IsValid)
            {
                segment.UserId = userId!;
                segment.CreatedAt = DateTime.UtcNow;

                _context.Add(segment);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Contact segment created successfully!";
                return RedirectToAction(nameof(Index));
            }
            
            return View(segment);
        }

        // GET: ContactSegments/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var userId = _userManager.GetUserId(User);
            var segment = await _context.ContactSegments
                .FirstOrDefaultAsync(s => s.Id == id && s.UserId == userId);

            if (segment == null) return NotFound();

            return View(segment);
        }

        // POST: ContactSegments/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Description,Criteria,IsActive")] ContactSegment segment)
        {
            var userId = _userManager.GetUserId(User);
            
            if (id != segment.Id) return NotFound();

            var existingSegment = await _context.ContactSegments
                .FirstOrDefaultAsync(s => s.Id == id && s.UserId == userId);

            if (existingSegment == null) return NotFound();

            ModelState.Remove("UserId");
            ModelState.Remove("User");

            if (ModelState.IsValid)
            {
                try
                {
                    existingSegment.Name = segment.Name;
                    existingSegment.Description = segment.Description;
                    existingSegment.Criteria = segment.Criteria;
                    existingSegment.IsActive = segment.IsActive;
                    existingSegment.UpdatedAt = DateTime.UtcNow;

                    _context.Update(existingSegment);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Contact segment updated successfully!";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ContactSegmentExists(segment.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }
            return View(segment);
        }

        // GET: ContactSegments/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var userId = _userManager.GetUserId(User);
            var segment = await _context.ContactSegments
                .FirstOrDefaultAsync(s => s.Id == id && s.UserId == userId);

            if (segment == null) return NotFound();

            return View(segment);
        }

        // POST: ContactSegments/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var userId = _userManager.GetUserId(User);
            var segment = await _context.ContactSegments
                .FirstOrDefaultAsync(s => s.Id == id && s.UserId == userId);

            if (segment != null)
            {
                _context.ContactSegments.Remove(segment);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Contact segment deleted successfully!";
            }

            return RedirectToAction(nameof(Index));
        }

        private bool ContactSegmentExists(int id)
        {
            return _context.ContactSegments.Any(e => e.Id == id);
        }
    }
} 