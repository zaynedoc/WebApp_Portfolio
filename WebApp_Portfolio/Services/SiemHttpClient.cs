using Microsoft.Extensions.Options;
using Serilog.Sinks.Http;
using WebApp_Portfolio.Configuration;

namespace WebApp_Portfolio.Services
{
    public class SiemHttpClient : IHttpClient
    {
        private readonly HttpClient _httpClient;
        private readonly SiemSettings _settings;

        public SiemHttpClient(IOptions<SiemSettings> settings)
        {
            _settings = settings.Value;

            // Create handler that bypasses SSL certificate validation for development
            var handler = new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback =
                    HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
            };

            _httpClient = new HttpClient(handler)
            {
                Timeout = TimeSpan.FromSeconds(_settings.TimeoutSeconds)
            };

            // Add API key header if configured
            if (!string.IsNullOrEmpty(_settings.ApiKey))
            {
                _httpClient.DefaultRequestHeaders.Add(
                    _settings.ApiKeyHeaderName,
                    _settings.ApiKey);
            }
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