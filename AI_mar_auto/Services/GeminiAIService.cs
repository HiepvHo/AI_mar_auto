using System.Text;
using System.Text.Json;

namespace AI_mar_auto.Services
{
    public class GeminiAIService : IGeminiAIService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly ILogger<GeminiAIService> _logger;
        private readonly string _apiKey;

        public GeminiAIService(
            HttpClient httpClient,
            IConfiguration configuration,
            ILogger<GeminiAIService> logger)
        {
            _httpClient = httpClient;
            _configuration = configuration;
            _logger = logger;
            _apiKey = _configuration["GoogleCloud:GeminiApiKey"] ?? throw new ArgumentException("GoogleCloud:GeminiApiKey not configured");
        }

        public async Task<string> GenerateEmailContentAsync(string prompt, string? productInfo = null, string? targetAudience = null)
        {
            try
            {
                var fullPrompt = BuildEmailPrompt(prompt, productInfo, targetAudience);
                return await CallGeminiAsync(fullPrompt);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating email content with Gemini AI");
                return "Error generating content. Please try again.";
            }
        }

        public async Task<string> GenerateEmailSubjectAsync(string content, string? targetAudience = null)
        {
            try
            {
                var prompt = $@"
                Generate 5 compelling email subject lines for the following email content.
                Target audience: {targetAudience ?? "General"}
                
                Email content:
                {content}
                
                Requirements:
                - Keep subject lines under 50 characters
                - Make them attention-grabbing but not spammy
                - Focus on benefits and value
                - Avoid excessive punctuation
                
                Return only the subject lines, numbered 1-5:";

                return await CallGeminiAsync(prompt);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating email subject with Gemini AI");
                return "New Opportunity - Don't Miss Out!";
            }
        }

        public async Task<string> PersonalizeEmailContentAsync(string baseContent, string contactName, string? companyName = null, Dictionary<string, string>? customFields = null)
        {
            try
            {
                var customFieldsText = customFields != null 
                    ? string.Join(", ", customFields.Select(kv => $"{kv.Key}: {kv.Value}"))
                    : "None";

                var prompt = $@"
                Personalize the following email content for:
                - Contact Name: {contactName}
                - Company: {companyName ?? "Not specified"}
                - Additional info: {customFieldsText}
                
                Original content:
                {baseContent}
                
                Instructions:
                - Replace generic greetings with personalized ones
                - Incorporate the contact's name naturally throughout
                - If company is provided, mention it relevantly
                - Keep the same tone and key message
                - Make it feel personal but professional
                
                Return only the personalized email content:";

                return await CallGeminiAsync(prompt);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error personalizing email content with Gemini AI");
                return baseContent.Replace("[Name]", contactName).Replace("[Company]", companyName ?? "your company");
            }
        }

        public async Task<List<string>> GenerateEmailVariationsAsync(string baseContent, int numberOfVariations = 3)
        {
            try
            {
                var prompt = $@"
                Create {numberOfVariations} different variations of the following email content.
                Each variation should:
                - Maintain the same core message and call-to-action
                - Use different wording, structure, and approach
                - Have distinct personality (professional, friendly, urgent, etc.)
                - Be of similar length
                
                Original email:
                {baseContent}
                
                Return {numberOfVariations} variations, clearly separated by '---VARIATION---':";

                var response = await CallGeminiAsync(prompt);
                var variations = response.Split(new[] { "---VARIATION---" }, StringSplitOptions.RemoveEmptyEntries)
                                       .Select(v => v.Trim())
                                       .Where(v => !string.IsNullOrEmpty(v))
                                       .ToList();

                return variations.Any() ? variations : new List<string> { baseContent };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating email variations with Gemini AI");
                return new List<string> { baseContent };
            }
        }

        public async Task<string> OptimizeEmailContentAsync(string content, string optimizationGoal = "engagement")
        {
            try
            {
                var prompt = $@"
                Optimize the following email content for {optimizationGoal}.
                
                Original email:
                {content}
                
                Optimization guidelines:
                - Improve readability and flow
                - Strengthen the call-to-action
                - Remove unnecessary words
                - Make it more compelling
                - Ensure mobile-friendly formatting
                - Focus on benefits over features
                
                Return the optimized email content:";

                return await CallGeminiAsync(prompt);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error optimizing email content with Gemini AI");
                return content;
            }
        }

        private string BuildEmailPrompt(string prompt, string? productInfo = null, string? targetAudience = null)
        {
            return $@"
            Bạn là một chuyên gia viết email marketing chuyên nghiệp. Tạo một email marketing dựa trên yêu cầu sau:
            
            Yêu cầu chính: {prompt}
            Thông tin sản phẩm/dịch vụ: {productInfo ?? "Chưa được chỉ định"}
            Đối tượng khách hàng: {targetAudience ?? "Khách hàng doanh nghiệp tổng quát"}
            
            Yêu cầu format email:
            - Bắt đầu với: Chào bạn [Name],
            - Giới thiệu công ty/tổ chức ngắn gọn
            - Nội dung chính: mô tả sản phẩm/dịch vụ/sự kiện với giá trị cụ thể
            - Call-to-action rõ ràng (liên hệ, đăng ký, tham gia...)
            - Kết thúc với: Thanks & Regards,
            - Không sử dụng HTML tags, chỉ text thuần
            - Tone chuyên nghiệp, lịch sự
            - Độ dài vừa phải (3-5 đoạn)
            
            Template mẫu:
            Chào bạn [Name],
            
            [Giới thiệu ngắn về công ty/tổ chức]
            
            [Nội dung chính về sản phẩm/dịch vụ/sự kiện]
            
            [Call-to-action và thông tin liên hệ]
            
            Thanks & Regards,
            
            Hãy tạo email theo format này bằng tiếng Việt, KHÔNG sử dụng HTML:";
        }

        private async Task<string> CallGeminiAsync(string prompt)
        {
            try
            {
                var url = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.0-flash-exp:generateContent?key={_apiKey}";
                
                var requestBody = new
                {
                    contents = new[]
                    {
                        new
                        {
                            parts = new[]
                            {
                                new { text = prompt }
                            }
                        }
                    }
                };

                var json = JsonSerializer.Serialize(requestBody);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync(url, content);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    var jsonResponse = JsonSerializer.Deserialize<JsonElement>(responseContent);
                    
                    if (jsonResponse.TryGetProperty("candidates", out var candidates) &&
                        candidates.GetArrayLength() > 0)
                    {
                        var firstCandidate = candidates[0];
                        if (firstCandidate.TryGetProperty("content", out var contentProp) &&
                            contentProp.TryGetProperty("parts", out var parts) &&
                            parts.GetArrayLength() > 0)
                        {
                            var firstPart = parts[0];
                            if (firstPart.TryGetProperty("text", out var textProp))
                            {
                                return textProp.GetString() ?? "No content generated.";
                            }
                        }
                    }
                }
                else
                {
                    _logger.LogError("Gemini API error: {StatusCode} - {Content}", response.StatusCode, responseContent);
                }

                return "Unable to generate content. Please try again.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calling Gemini API");
                return "Error calling AI service. Please try again.";
            }
        }
    }
} 