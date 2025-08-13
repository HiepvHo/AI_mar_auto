using AI_mar_auto.Data;
using AI_mar_auto.Models;
using CsvHelper;
using CsvHelper.Configuration;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using System.Text;

namespace AI_mar_auto.Services
{
    public class CsvImportService : ICsvImportService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<CsvImportService> _logger;

        public CsvImportService(ApplicationDbContext context, ILogger<CsvImportService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<CsvImportResult> ImportContactsFromCsvAsync(Stream csvStream, string userId)
        {
            var result = new CsvImportResult();

            try
            {
                csvStream.Position = 0;
                using var reader = new StreamReader(csvStream);
                using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);

                // Configure CSV reader
                csv.Context.RegisterClassMap<ContactCsvMap>();

                var contacts = new List<Contact>();
                var existingEmails = new HashSet<string>();

                // Get existing emails to avoid duplicates
                var existingContactEmails = await _context.Contacts
                    .Where(c => c.UserId == userId)
                    .Select(c => c.Email.ToLower())
                    .ToListAsync();

                existingEmails.UnionWith(existingContactEmails);

                await foreach (var record in csv.GetRecordsAsync<ContactCsvRecord>())
                {
                    result.TotalRows++;

                    try
                    {
                        // Validate email
                        if (string.IsNullOrWhiteSpace(record.Email))
                        {
                            result.Errors.Add($"Row {result.TotalRows}: Email is required");
                            result.FailedImports++;
                            continue;
                        }

                        var email = record.Email.Trim().ToLower();

                        // Check for duplicates
                        if (existingEmails.Contains(email))
                        {
                            result.Errors.Add($"Row {result.TotalRows}: Email {email} already exists");
                            result.FailedImports++;
                            continue;
                        }

                        // Validate email format
                        if (!IsValidEmail(email))
                        {
                            result.Errors.Add($"Row {result.TotalRows}: Invalid email format: {email}");
                            result.FailedImports++;
                            continue;
                        }

                        var contact = new Contact
                        {
                            Email = email,
                            FirstName = record.FirstName?.Trim(),
                            LastName = record.LastName?.Trim(),
                            Company = record.Company?.Trim(),
                            Phone = record.PhoneNumber?.Trim(),
                            UserId = userId,
                            CreatedAt = DateTime.UtcNow,
                            IsSubscribed = true,
                            IsActive = true
                        };

                        // Handle tags if present
                        if (!string.IsNullOrWhiteSpace(record.CustomFields))
                        {
                            contact.Tags = record.CustomFields;
                        }

                        contacts.Add(contact);
                        existingEmails.Add(email);
                        result.SuccessfulImports++;
                    }
                    catch (Exception ex)
                    {
                        result.Errors.Add($"Row {result.TotalRows}: {ex.Message}");
                        result.FailedImports++;
                        _logger.LogError(ex, $"Error processing CSV row {result.TotalRows}");
                    }
                }

                // Save contacts to database
                if (contacts.Any())
                {
                    await _context.Contacts.AddRangeAsync(contacts);
                    await _context.SaveChangesAsync();
                    result.ImportedContacts = contacts;
                }

                _logger.LogInformation($"CSV import completed: {result.SuccessfulImports} successful, {result.FailedImports} failed");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during CSV import");
                result.Errors.Add($"Import failed: {ex.Message}");
            }

            return result;
        }

        public async Task<CsvImportResult> ImportContactsFromFileAsync(string filePath, string userId)
        {
            using var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
            return await ImportContactsFromCsvAsync(stream, userId);
        }

        public async Task<string> ExportContactsToCsvAsync(string userId, List<int>? contactIds = null)
        {
            try
            {
                var query = _context.Contacts.Where(c => c.UserId == userId);

                if (contactIds != null && contactIds.Any())
                {
                    query = query.Where(c => contactIds.Contains(c.Id));
                }

                var contacts = await query.ToListAsync();

                using var memoryStream = new MemoryStream();
                using var writer = new StreamWriter(memoryStream, Encoding.UTF8);
                using var csv = new CsvWriter(writer, CultureInfo.InvariantCulture);

                csv.Context.RegisterClassMap<ContactCsvMap>();

                var records = contacts.Select(c => new ContactCsvRecord
                {
                    Email = c.Email,
                    FirstName = c.FirstName,
                    LastName = c.LastName,
                    Company = c.Company,
                    PhoneNumber = c.Phone,
                    CustomFields = c.Tags
                });

                await csv.WriteRecordsAsync(records);
                await writer.FlushAsync();

                return Convert.ToBase64String(memoryStream.ToArray());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error exporting contacts to CSV");
                throw;
            }
        }

        public async Task<bool> ValidateCsvFormatAsync(Stream csvStream)
        {
            try
            {
                csvStream.Position = 0;
                using var reader = new StreamReader(csvStream);
                using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);

                await csv.ReadAsync();
                csv.ReadHeader();

                var headers = csv.HeaderRecord;
                
                // Check for required header (Email)
                return headers != null && headers.Any(h => h.Equals("Email", StringComparison.OrdinalIgnoreCase));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error validating CSV format");
                return false;
            }
        }

        public async Task<List<string>> GetCsvHeadersAsync(Stream csvStream)
        {
            try
            {
                csvStream.Position = 0;
                using var reader = new StreamReader(csvStream);
                using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);

                await csv.ReadAsync();
                csv.ReadHeader();

                return csv.HeaderRecord?.ToList() ?? new List<string>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error reading CSV headers");
                return new List<string>();
            }
        }

        private static bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }
    }

    // CSV mapping classes
    public class ContactCsvRecord
    {
        public string Email { get; set; } = string.Empty;
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Company { get; set; }
        public string? PhoneNumber { get; set; }
        public string? CustomFields { get; set; }
    }

    public class ContactCsvMap : ClassMap<ContactCsvRecord>
    {
        public ContactCsvMap()
        {
            Map(m => m.Email).Name("Email");
            Map(m => m.FirstName).Name("FirstName", "First Name", "first_name");
            Map(m => m.LastName).Name("LastName", "Last Name", "last_name");
            Map(m => m.Company).Name("Company", "company");
            Map(m => m.PhoneNumber).Name("PhoneNumber", "Phone Number", "Phone", "phone_number");
            Map(m => m.CustomFields).Name("CustomFields", "Custom Fields", "Tags", "custom_fields").Optional();
        }
    }
} 