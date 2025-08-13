using AI_mar_auto.Data;
using AI_mar_auto.Models;
using AI_mar_auto.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AI_mar_auto.Controllers
{
    [Authorize]
    public class ContactsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ICsvImportService _csvImportService;
        private readonly ILogger<ContactsController> _logger;

        public ContactsController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            ICsvImportService csvImportService,
            ILogger<ContactsController> logger)
        {
            _context = context;
            _userManager = userManager;
            _csvImportService = csvImportService;
            _logger = logger;
        }

        // GET: Contacts
        public async Task<IActionResult> Index(string searchString, int pageNumber = 1, int pageSize = 20)
        {
            var userId = _userManager.GetUserId(User);
            var contactsQuery = _context.Contacts.Where(c => c.UserId == userId);

            if (!string.IsNullOrEmpty(searchString))
            {
                contactsQuery = contactsQuery.Where(c => 
                    c.Email.Contains(searchString) ||
                    (c.FirstName != null && c.FirstName.Contains(searchString)) ||
                    (c.LastName != null && c.LastName.Contains(searchString)) ||
                    (c.Company != null && c.Company.Contains(searchString)));
            }

            var totalContacts = await contactsQuery.CountAsync();
            var contacts = await contactsQuery
                .OrderByDescending(c => c.CreatedAt)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.CurrentSearch = searchString;
            ViewBag.PageNumber = pageNumber;
            ViewBag.PageSize = pageSize;
            ViewBag.TotalContacts = totalContacts;
            ViewBag.TotalPages = (int)Math.Ceiling(totalContacts / (double)pageSize);

            return View(contacts);
        }

        // GET: Contacts/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var userId = _userManager.GetUserId(User);
            var contact = await _context.Contacts
                .Include(c => c.EmailTrackings)
                .Include(c => c.CampaignContacts)
                .ThenInclude(cc => cc.Campaign)
                .FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);

            if (contact == null) return NotFound();

            return View(contact);
        }

        // GET: Contacts/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Contacts/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Email,FirstName,LastName,Company,Phone,Tags,IsSubscribed,IsActive")] Contact contact)
        {
            _logger.LogInformation("Create POST called with contact: {Email}", contact?.Email);
            
            // Remove UserId and User from ModelState as they will be set manually
            ModelState.Remove("UserId");
            ModelState.Remove("User");
            
            // Log validation errors for debugging
            if (!ModelState.IsValid)
            {
                foreach (var error in ModelState)
                {
                    _logger.LogWarning("ModelState error for {Key}: {Errors}", 
                        error.Key, string.Join(", ", error.Value.Errors.Select(e => e.ErrorMessage)));
                }
            }
            
            if (ModelState.IsValid)
            {
                var userId = _userManager.GetUserId(User);
                
                // Check for duplicate email
                var existingContact = await _context.Contacts
                    .FirstOrDefaultAsync(c => c.Email == contact.Email && c.UserId == userId);

                if (existingContact != null)
                {
                    ModelState.AddModelError("Email", "A contact with this email already exists.");
                    return View(contact);
                }

                contact.UserId = userId!;
                contact.CreatedAt = DateTime.UtcNow;
                // Keep the values from the form, don't override them

                _context.Add(contact);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Contact created successfully!";
                return RedirectToAction(nameof(Index));
            }
            
            // Add error message for failed validation
            TempData["ErrorMessage"] = "Please check the form for errors and try again.";
            return View(contact);
        }

        // GET: Contacts/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var userId = _userManager.GetUserId(User);
            var contact = await _context.Contacts
                .FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);

            if (contact == null) return NotFound();

            return View(contact);
        }

        // POST: Contacts/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Email,FirstName,LastName,Company,Phone,Tags,IsSubscribed,IsActive")] Contact contact)
        {
            if (id != contact.Id) return NotFound();

            var userId = _userManager.GetUserId(User);
            var existingContact = await _context.Contacts
                .FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);

            if (existingContact == null) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    // Check for duplicate email (excluding current contact)
                    var duplicateContact = await _context.Contacts
                        .FirstOrDefaultAsync(c => c.Email == contact.Email && c.UserId == userId && c.Id != id);

                    if (duplicateContact != null)
                    {
                        ModelState.AddModelError("Email", "A contact with this email already exists.");
                        return View(contact);
                    }

                    // Update fields
                    existingContact.Email = contact.Email;
                    existingContact.FirstName = contact.FirstName;
                    existingContact.LastName = contact.LastName;
                    existingContact.Company = contact.Company;
                    existingContact.Phone = contact.Phone;
                    existingContact.Tags = contact.Tags;
                    existingContact.IsSubscribed = contact.IsSubscribed;
                    existingContact.IsActive = contact.IsActive;
                    existingContact.UpdatedAt = DateTime.UtcNow;

                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Contact updated successfully!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ContactExists(contact.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(contact);
        }

        // GET: Contacts/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var userId = _userManager.GetUserId(User);
            var contact = await _context.Contacts
                .FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);

            if (contact == null) return NotFound();

            return View(contact);
        }

        // POST: Contacts/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var userId = _userManager.GetUserId(User);
            var contact = await _context.Contacts
                .Include(c => c.CampaignContacts)
                .FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);

            if (contact != null)
            {
                try
                {
                    // Delete related CampaignContacts first
                    if (contact.CampaignContacts?.Any() == true)
                    {
                        _context.CampaignContacts.RemoveRange(contact.CampaignContacts);
                    }

                    // Delete related EmailTrackings
                    var emailTrackings = await _context.EmailTrackings
                        .Where(et => et.ContactId == id)
                        .ToListAsync();
                    _context.EmailTrackings.RemoveRange(emailTrackings);

                    // Now delete the contact
                    _context.Contacts.Remove(contact);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Contact deleted successfully!";
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"Error deleting contact {id}");
                    TempData["ErrorMessage"] = "An error occurred while deleting the contact.";
                }
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Contacts/Import
        public IActionResult Import()
        {
            return View();
        }

        // POST: Contacts/Import
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Import(IFormFile csvFile)
        {
            if (csvFile == null || csvFile.Length == 0)
            {
                ModelState.AddModelError("csvFile", "Please select a CSV file to upload.");
                return View();
            }

            if (!csvFile.FileName.EndsWith(".csv", StringComparison.OrdinalIgnoreCase))
            {
                ModelState.AddModelError("csvFile", "Please upload a CSV file.");
                return View();
            }

            var userId = _userManager.GetUserId(User)!;

            try
            {
                using var stream = csvFile.OpenReadStream();
                
                // Validate CSV format first
                var isValid = await _csvImportService.ValidateCsvFormatAsync(stream);
                if (!isValid)
                {
                    ModelState.AddModelError("csvFile", "Invalid CSV format. Please ensure the file has an 'Email' column.");
                    return View();
                }

                // Import contacts
                var result = await _csvImportService.ImportContactsFromCsvAsync(stream, userId);

                TempData["ImportResult"] = $"Import completed: {result.SuccessfulImports} successful, {result.FailedImports} failed";
                
                if (result.Errors.Any())
                {
                    TempData["ImportErrors"] = string.Join("<br/>", result.Errors.Take(10)); // Show first 10 errors
                }

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error importing CSV file");
                ModelState.AddModelError("csvFile", "An error occurred while importing the file. Please try again.");
                return View();
            }
        }

        // GET: Contacts/Export
        public async Task<IActionResult> Export()
        {
            try
            {
                var userId = _userManager.GetUserId(User)!;
                var csvContent = await _csvImportService.ExportContactsToCsvAsync(userId);
                
                var csvBytes = Convert.FromBase64String(csvContent);
                var fileName = $"contacts_{DateTime.UtcNow:yyyyMMdd_HHmmss}.csv";
                
                return File(csvBytes, "text/csv", fileName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error exporting contacts");
                TempData["ErrorMessage"] = "An error occurred while exporting contacts.";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Contacts/BulkDelete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BulkDelete(List<int> selectedIds)
        {
            if (selectedIds == null || !selectedIds.Any())
            {
                TempData["ErrorMessage"] = "No contacts selected for deletion.";
                return RedirectToAction(nameof(Index));
            }

            var userId = _userManager.GetUserId(User);
            var contactsToDelete = await _context.Contacts
                .Where(c => selectedIds.Contains(c.Id) && c.UserId == userId)
                .ToListAsync();

            if (contactsToDelete.Any())
            {
                _context.Contacts.RemoveRange(contactsToDelete);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"{contactsToDelete.Count} contacts deleted successfully!";
            }

            return RedirectToAction(nameof(Index));
        }

        private bool ContactExists(int id)
        {
            return _context.Contacts.Any(e => e.Id == id);
        }
    }
} 