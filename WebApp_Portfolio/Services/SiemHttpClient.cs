/*
 * SiemHttpClient.cs - Custom HTTP client for Serilog HTTP Sink
 * 
 * Implements IHttpClient for Serilog.Sinks.Http to send security events
 * to the ZED-SIEM API with proper authentication headers.
 * 
 * Handles both HTTP (Docker internal) and HTTPS (external) connections.
 */

using Microsoft.Extensions.Options;
using Serilog.Sinks.Http;
using WebApp_Portfolio.Configuration;

namespace WebApp_Portfolio.Services
{
    /// <summary>
    /// Custom HTTP client for Serilog HTTP Sink that adds API key authentication.
    /// Supports both HTTP (for Docker internal networking) and HTTPS (for external connections).
    /// </summary>
    public class SiemHttpClient : IHttpClient
    {
        private readonly HttpClient _httpClient;
        private readonly SiemSettings _settings;

        public SiemHttpClient(IOptions<SiemSettings> settings)
        {
            _settings = settings.Value;
            
            _httpClient = CreateHttpClient();

            // Add API key header if configured
            if (!string.IsNullOrEmpty(_settings.ApiKey))
            {
                _httpClient.DefaultRequestHeaders.Add(
                    _settings.ApiKeyHeaderName,
                    _settings.ApiKey);
            }
        }

        private HttpClient CreateHttpClient()
        {
            // For HTTP endpoints (Docker internal networking), no special handling needed
            // For HTTPS endpoints, use default certificate validation (secure by default)
            var handler = new HttpClientHandler();
            
            // Only bypass SSL validation in Development environment for localhost/self-signed certs
            // In Docker, internal communication uses HTTP so this won't apply
            var isDevelopment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Development";
            var isHttpsEndpoint = _settings.EndpointUrl?.StartsWith("https://", StringComparison.OrdinalIgnoreCase) ?? false;
            
            if (isDevelopment && isHttpsEndpoint)
            {
                // Development only: Allow self-signed certificates for local testing
                handler.ServerCertificateCustomValidationCallback = 
                    HttpClientHandler.DangerousAcceptAnyServerCertificateValidator;
            }

            return new HttpClient(handler)
            {
                Timeout = TimeSpan.FromSeconds(_settings.TimeoutSeconds)
            };
        }

        public void Configure(IConfiguration configuration)
        {
            // Configuration is handled via DI in constructor
        }

        public async Task<HttpResponseMessage> PostAsync(string requestUri, Stream contentStream, CancellationToken cancellationToken)
        {
            using var content = new StreamContent(contentStream);
            content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/json");

            return await _httpClient.PostAsync(requestUri, content, cancellationToken);
        }

        public void Dispose()
        {
            _httpClient.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}