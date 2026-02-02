/*
 * SiemSettings.cs - Configuration settings for SIEM integration
 * 
 * Contains configuration options for connecting to the SIEM system.
 * Serilog handles batching, retries, and forwarding via HTTP sink.
 */

namespace WebApp_Portfolio.Configuration
{
    /// <summary>
    /// Configuration settings for SIEM integration.
    /// </summary>
    public class SiemSettings
    {
        /// <summary>
        /// Configuration section name in appsettings.json.
        /// </summary>
        public const string SectionName = "Siem";

        /// <summary>
        /// Whether SIEM integration is enabled.
        /// </summary>
        public bool Enabled { get; set; } = false;

        /// <summary>
        /// Base URL of the SIEM API endpoint.
        /// Example: "https://siem.yourdomain.com/api/events"
        /// </summary>
        public string EndpointUrl { get; set; } = string.Empty;

        /// <summary>
        /// API key for authenticating with the SIEM system.
        /// Should be stored in secrets/Key Vault in production.
        /// </summary>
        public string ApiKey { get; set; } = string.Empty;

        /// <summary>
        /// Name of the HTTP header to use for API key authentication.
        /// </summary>
        public string ApiKeyHeaderName { get; set; } = "X-API-Key";

        /// <summary>
        /// Timeout in seconds for SIEM API requests.
        /// </summary>
        public int TimeoutSeconds { get; set; } = 30;

        /// <summary>
        /// Minimum severity level to send to SIEM.
        /// Options: Debug, Info, Medium, High, Critical
        /// </summary>
        public string MinimumSeverity { get; set; } = "Info";
    }
}
