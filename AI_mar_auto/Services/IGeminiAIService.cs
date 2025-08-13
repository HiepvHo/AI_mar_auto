namespace AI_mar_auto.Services
{
    public interface IGeminiAIService
    {
        Task<string> GenerateEmailContentAsync(string prompt, string? productInfo = null, string? targetAudience = null);
        Task<string> GenerateEmailSubjectAsync(string content, string? targetAudience = null);
        Task<string> PersonalizeEmailContentAsync(string baseContent, string contactName, string? companyName = null, Dictionary<string, string>? customFields = null);
        Task<List<string>> GenerateEmailVariationsAsync(string baseContent, int numberOfVariations = 3);
        Task<string> OptimizeEmailContentAsync(string content, string optimizationGoal = "engagement");
    }
} 