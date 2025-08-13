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
    public class CampaignsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IEmailService _emailService;
        private readonly IGeminiAIService _geminiAIService; // Re-enabled with HTTP client
        private readonly ILogger<CampaignsController> _logger;

        public CampaignsController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            IEmailService emailService,
            IGeminiAIService geminiAIService, // Re-enabled with HTTP client
            ILogger<CampaignsController> logger)
        {
            _context = context;
            _userManager = userManager;
            _emailService = emailService;
            _geminiAIService = geminiAIService; // Re-enabled with HTTP client
            _logger = logger;
        }

        // GET: Campaigns
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);
            var campaigns = await _context.Campaigns
                .Where(c => c.UserId == userId)
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();

            return View(campaigns);
        }

        // GET: Campaigns/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var userId = _userManager.GetUserId(User);
            var campaign = await _context.Campaigns
                .Include(c => c.CampaignContacts)
                .ThenInclude(cc => cc.Contact)
                .Include(c => c.EmailTrackings)
                .FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);

            if (campaign == null) return NotFound();

            return View(campaign);
        }

        // GET: Campaigns/Create
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [IgnoreAntiforgeryToken]
        public async Task<IActionResult> GenerateAIContent([FromBody] GenerateAIRequest request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.Prompt))
                {
                    return BadRequest("Prompt không được để trống");
                }

                var content = await _geminiAIService.GenerateEmailContentAsync(request.Prompt);
                
                return Json(new { content = content });
            }
            catch (Exception ex)
            {
                return BadRequest($"Lỗi khi tạo nội dung AI: {ex.Message}");
            }
        }

        public class GenerateAIRequest
        {
            public string Prompt { get; set; } = string.Empty;
        }

        // POST: Campaigns/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Campaign campaign)
        {
            // Remove validation for fields we set manually
            ModelState.Remove("UserId");
            ModelState.Remove("User");
            ModelState.Remove("CreatedAt");
            
            // Log validation errors for debugging
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Campaign creation failed due to validation errors:");
                foreach (var error in ModelState)
                {
                    foreach (var errorMessage in error.Value.Errors)
                    {
                        _logger.LogWarning($"Field: {error.Key}, Error: {errorMessage.ErrorMessage}");
                    }
                }
                TempData["ErrorMessage"] = "Please check all required fields and try again.";
                return View(campaign);
            }

            try
            {
                var userId = _userManager.GetUserId(User);
                campaign.UserId = userId!;
                campaign.CreatedAt = DateTime.UtcNow;

                // Generate AI content if requested (re-enabled)
                if (campaign.IsAiGenerated && !string.IsNullOrWhiteSpace(campaign.AiPrompt))
                {
                    try
                    {
                        campaign.AiGeneratedContent = await _geminiAIService.GenerateEmailContentAsync(campaign.AiPrompt);
                        if (string.IsNullOrWhiteSpace(campaign.HtmlContent))
                        {
                            campaign.HtmlContent = campaign.AiGeneratedContent;
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error generating AI content for campaign");
                        TempData["ErrorMessage"] = "Failed to generate AI content. Please try again.";
                        return View(campaign);
                    }
                }

                _context.Add(campaign);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Campaign created successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating campaign");
                TempData["ErrorMessage"] = "An error occurred while creating the campaign. Please try again.";
                return View(campaign);
            }
        }

        // GET: Campaigns/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var userId = _userManager.GetUserId(User);
            var campaign = await _context.Campaigns
                .FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);

            if (campaign == null) return NotFound();

            return View(campaign);
        }

        // POST: Campaigns/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Campaign campaign)
        {
            if (id != campaign.Id) return NotFound();

            var userId = _userManager.GetUserId(User);
            var existingCampaign = await _context.Campaigns
                .FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);

            if (existingCampaign == null) return NotFound();

            // Remove validation for fields we don't update from form
            ModelState.Remove("UserId");
            ModelState.Remove("User");
            ModelState.Remove("CreatedAt");
            ModelState.Remove("UpdatedAt");

            if (ModelState.IsValid)
            {
                try
                {
                    // Update fields
                    existingCampaign.Name = campaign.Name;
                    existingCampaign.Description = campaign.Description;
                    existingCampaign.Subject = campaign.Subject;
                    existingCampaign.HtmlContent = campaign.HtmlContent;
                    existingCampaign.PlainTextContent = campaign.PlainTextContent;
                    existingCampaign.FromEmail = campaign.FromEmail;
                    existingCampaign.FromName = campaign.FromName;
                    existingCampaign.ScheduledAt = campaign.ScheduledAt;
                    existingCampaign.IsAiGenerated = campaign.IsAiGenerated;
                    existingCampaign.AiPrompt = campaign.AiPrompt;
                    existingCampaign.UpdatedAt = DateTime.UtcNow;

                    // Generate AI content if requested (re-enabled)
                    if (campaign.IsAiGenerated && !string.IsNullOrWhiteSpace(campaign.AiPrompt))
                    {
                        try
                        {
                            existingCampaign.AiGeneratedContent = await _geminiAIService.GenerateEmailContentAsync(campaign.AiPrompt);
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, "Error generating AI content for campaign update");
                            TempData["ErrorMessage"] = "Failed to generate AI content. Campaign updated without AI content.";
                        }
                    }

                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Campaign updated successfully!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CampaignExists(campaign.Id))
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
            return View(campaign);
        }

        // GET: Campaigns/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var userId = _userManager.GetUserId(User);
            var campaign = await _context.Campaigns
                .FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);

            if (campaign == null) return NotFound();

            return View(campaign);
        }

        // POST: Campaigns/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var userId = _userManager.GetUserId(User);
            var campaign = await _context.Campaigns
                .Include(c => c.CampaignContacts)
                .FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);

            if (campaign != null)
            {
                try
                {
                    // Delete related EmailTrackings first
                    var emailTrackings = await _context.EmailTrackings
                        .Where(et => et.CampaignId == id)
                        .ToListAsync();
                    _context.EmailTrackings.RemoveRange(emailTrackings);

                    // Delete related CampaignContacts
                    if (campaign.CampaignContacts?.Any() == true)
                    {
                        _context.CampaignContacts.RemoveRange(campaign.CampaignContacts);
                    }

                    // Now delete the campaign
                    _context.Campaigns.Remove(campaign);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Campaign deleted successfully!";
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"Error deleting campaign {id}");
                    TempData["ErrorMessage"] = "An error occurred while deleting the campaign.";
                }
            }

            return RedirectToAction(nameof(Index));
        }

        // POST: Campaigns/Send/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Send(int id)
        {
            var userId = _userManager.GetUserId(User);
            var campaign = await _context.Campaigns
                .Include(c => c.CampaignContacts)
                .ThenInclude(cc => cc.Contact)
                .FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);

            if (campaign == null) return NotFound();

            if (campaign.Status != CampaignStatus.Draft && campaign.Status != CampaignStatus.Scheduled)
            {
                TempData["ErrorMessage"] = "Campaign cannot be sent in its current status.";
                return RedirectToAction(nameof(Details), new { id });
            }

            var contacts = campaign.CampaignContacts.Select(cc => cc.Contact).ToList();

            if (!contacts.Any())
            {
                TempData["ErrorMessage"] = "No contacts assigned to this campaign.";
                return RedirectToAction(nameof(Details), new { id });
            }

            try
            {
                campaign.Status = CampaignStatus.Running;
                campaign.SentAt = DateTime.UtcNow;
                campaign.TotalRecipients = contacts.Count;

                await _context.SaveChangesAsync();

                // Send emails (this should be done in background job in production)
                var success = await _emailService.SendCampaignEmailAsync(campaign, contacts);

                if (success)
                {
                    campaign.Status = CampaignStatus.Completed;
                    TempData["SuccessMessage"] = $"Campaign sent successfully to {contacts.Count} contacts!";
                }
                else
                {
                    campaign.Status = CampaignStatus.Paused;
                    TempData["ErrorMessage"] = "Some emails failed to send. Please check the campaign details.";
                }

                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error sending campaign {id}");
                campaign.Status = CampaignStatus.Paused;
                await _context.SaveChangesAsync();
                TempData["ErrorMessage"] = "An error occurred while sending the campaign.";
            }

            return RedirectToAction(nameof(Details), new { id });
        }

        // GET: Campaigns/AssignContacts/5
        public async Task<IActionResult> AssignContacts(int? id)
        {
            if (id == null) return NotFound();

            var userId = _userManager.GetUserId(User);
            var campaign = await _context.Campaigns
                .Include(c => c.CampaignContacts)
                .ThenInclude(cc => cc.Contact)
                .FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);

            if (campaign == null) return NotFound();

            var allContacts = await _context.Contacts
                .Where(c => c.UserId == userId)
                .OrderBy(c => c.FirstName)
                .ThenBy(c => c.LastName)
                .ToListAsync();

            var assignedContactIds = campaign.CampaignContacts.Select(cc => cc.ContactId).ToHashSet();

            ViewData["Campaign"] = campaign;
            ViewData["AssignedContactIds"] = assignedContactIds;
            return View(allContacts);
        }

        // POST: Campaigns/AssignContacts/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AssignContacts(int id, List<int> selectedContactIds)
        {
            var userId = _userManager.GetUserId(User);
            var campaign = await _context.Campaigns
                .Include(c => c.CampaignContacts)
                .FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);

            if (campaign == null) return NotFound();

            // Remove existing assignments
            _context.CampaignContacts.RemoveRange(campaign.CampaignContacts);

            // Add new assignments
            if (selectedContactIds?.Any() == true)
            {
                var newAssignments = selectedContactIds.Select(contactId => new CampaignContact
                {
                    CampaignId = campaign.Id,
                    ContactId = contactId,
                    AddedAt = DateTime.UtcNow
                });

                _context.CampaignContacts.AddRange(newAssignments);
                campaign.TotalRecipients = selectedContactIds.Count;
            }
            else
            {
                campaign.TotalRecipients = 0;
            }

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Assigned {selectedContactIds?.Count ?? 0} contacts to campaign.";
            return RedirectToAction(nameof(Details), new { id });
        }

        private bool CampaignExists(int id)
        {
            return _context.Campaigns.Any(e => e.Id == id);
        }
    }
} 