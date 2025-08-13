using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using AI_mar_auto.Data;
using AI_mar_auto.Models;

namespace AI_mar_auto.Controllers
{
    [Authorize]
    public class EmailTemplatesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<EmailTemplatesController> _logger;

        public EmailTemplatesController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            ILogger<EmailTemplatesController> logger)
        {
            _context = context;
            _userManager = userManager;
            _logger = logger;
        }

        // GET: EmailTemplates
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);
            
            var templates = await _context.EmailTemplates
                .Where(t => t.UserId == userId)
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();

            return View(templates);
        }

        // GET: EmailTemplates/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var userId = _userManager.GetUserId(User);
            var template = await _context.EmailTemplates
                .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);

            if (template == null) return NotFound();

            return View(template);
        }

        // GET: EmailTemplates/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: EmailTemplates/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,Description,HtmlContent,Category,IsActive")] EmailTemplate template)
        {
            var userId = _userManager.GetUserId(User);
            
            ModelState.Remove("UserId");
            ModelState.Remove("User");
            
            if (ModelState.IsValid)
            {
                template.UserId = userId!;
                template.CreatedAt = DateTime.UtcNow;

                _context.Add(template);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Email template created successfully!";
                return RedirectToAction(nameof(Index));
            }
            
            return View(template);
        }

        // GET: EmailTemplates/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var userId = _userManager.GetUserId(User);
            var template = await _context.EmailTemplates
                .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);

            if (template == null) return NotFound();

            return View(template);
        }

        // POST: EmailTemplates/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Description,HtmlContent,Category,IsActive")] EmailTemplate template)
        {
            var userId = _userManager.GetUserId(User);
            
            if (id != template.Id) return NotFound();

            var existingTemplate = await _context.EmailTemplates
                .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);

            if (existingTemplate == null) return NotFound();

            ModelState.Remove("UserId");
            ModelState.Remove("User");

            if (ModelState.IsValid)
            {
                try
                {
                    existingTemplate.Name = template.Name;
                    existingTemplate.Description = template.Description;
                    existingTemplate.HtmlContent = template.HtmlContent;
                    existingTemplate.Category = template.Category;
                    existingTemplate.IsActive = template.IsActive;
                    existingTemplate.UpdatedAt = DateTime.UtcNow;

                    _context.Update(existingTemplate);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Email template updated successfully!";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EmailTemplateExists(template.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }
            return View(template);
        }

        // GET: EmailTemplates/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var userId = _userManager.GetUserId(User);
            var template = await _context.EmailTemplates
                .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);

            if (template == null) return NotFound();

            return View(template);
        }

        // POST: EmailTemplates/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var userId = _userManager.GetUserId(User);
            var template = await _context.EmailTemplates
                .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);

            if (template != null)
            {
                _context.EmailTemplates.Remove(template);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Email template deleted successfully!";
            }

            return RedirectToAction(nameof(Index));
        }

        private bool EmailTemplateExists(int id)
        {
            return _context.EmailTemplates.Any(e => e.Id == id);
        }
    }
} 