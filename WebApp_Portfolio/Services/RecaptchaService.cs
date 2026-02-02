using System.Text.Json;
using System.Text.Json.Serialization;

namespace WebApp_Portfolio.Services;

public class RecaptchaService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;
    private readonly ILogger<RecaptchaService> _logger;

    public RecaptchaService(HttpClient httpClient, IConfiguration configuration, ILogger<RecaptchaService> logger)
    {
        _httpClient = httpClient;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<bool> ValidateAsync(string recaptchaResponse)
    {
        if (string.IsNullOrEmpty(recaptchaResponse))
        {
            _logger.LogWarning("reCAPTCHA response is empty");
            return false;
        }

        var secretKey = _configuration["Recaptcha:SecretKey"];
        if (string.IsNullOrEmpty(secretKey))
        {
            _logger.LogError("reCAPTCHA secret key is not configured");
            return false;
        }

        try
        {
            var response = await _httpClient.PostAsync(
                "https://www.google.com/recaptcha/api/siteverify",
                new FormUrlEncodedContent(new Dictionary<string, string>
                {
                    { "secret", secretKey },
                    { "response", recaptchaResponse }
                }));

            var jsonResponse = await response.Content.ReadAsStringAsync();
            _logger.LogInformation("reCAPTCHA raw response: {Response}", jsonResponse);
            
            var result = JsonSerializer.Deserialize<RecaptchaResponse>(jsonResponse);

            if (result == null)
            {
                _logger.LogWarning("Failed to deserialize reCAPTCHA response");
                return false;
            }

            // For reCAPTCHA v3, check score threshold (0.5 is recommended)
            var minScore = _configuration.GetValue<double>("Recaptcha:MinScore", 0.5);
            
            if (!result.Success)
            {
                _logger.LogWarning("reCAPTCHA validation failed. Success={Success}, ErrorCodes={ErrorCodes}", 
                    result.Success,
                    result.ErrorCodes != null ? string.Join(", ", result.ErrorCodes) : "none");
                return false;
            }

            if (result.Score < minScore)
            {
                _logger.LogWarning("reCAPTCHA score {Score} is below minimum threshold {MinScore}", 
                    result.Score, minScore);
                return false;
            }

            _logger.LogInformation("reCAPTCHA validation successful with score {Score}", result.Score);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error validating reCAPTCHA");
            return false;
        }
    }

    private class RecaptchaResponse
    {
        [JsonPropertyName("success")]
        public bool Success { get; set; }
        
        [JsonPropertyName("score")]
        public double Score { get; set; }
        
        [JsonPropertyName("action")]
        public string? Action { get; set; }
        
        [JsonPropertyName("challenge_ts")]
        public DateTime ChallengeTs { get; set; }
        
        [JsonPropertyName("hostname")]
        public string? Hostname { get; set; }
        
        [JsonPropertyName("error-codes")]
        public string[]? ErrorCodes { get; set; }
    }
}
