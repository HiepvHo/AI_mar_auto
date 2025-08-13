using AI_mar_auto.Models;

namespace AI_mar_auto.Services
{
    public class CsvImportResult
    {
        public int TotalRows { get; set; }
        public int SuccessfulImports { get; set; }
        public int FailedImports { get; set; }
        public List<string> Errors { get; set; } = new List<string>();
        public List<Contact> ImportedContacts { get; set; } = new List<Contact>();
    }

    public interface ICsvImportService
    {
        Task<CsvImportResult> ImportContactsFromCsvAsync(Stream csvStream, string userId);
        Task<CsvImportResult> ImportContactsFromFileAsync(string filePath, string userId);
        Task<string> ExportContactsToCsvAsync(string userId, List<int>? contactIds = null);
        Task<bool> ValidateCsvFormatAsync(Stream csvStream);
        Task<List<string>> GetCsvHeadersAsync(Stream csvStream);
    }
} 