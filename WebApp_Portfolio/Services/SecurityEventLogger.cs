/*
 * SecurityEventLogger.cs - Service for logging security events
 * 
 * Provides a convenient API for logging security events with
 * automatic context extraction (IP, user agent, request path).
 * 
 * Uses Serilog for structured logging. Serilog handles forwarding
 * events to the SIEM via HTTP sink (industry-standard approach).
 */

using WebApp_Portfolio.Models;

namespace WebApp_Portfolio.Services
{
    /// <summary>
    /// Service for logging security events with automatic context extraction.
    /// Uses Serilog for structured logging with SIEM forwarding via HTTP sink.
    /// </summary>
    public class SecurityEventLogger : ISecurityEventLogger
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogger<SecurityEventLogger> _logger;

        public SecurityEventLogger(
            IHttpContextAccessor httpContextAccessor,
            ILogger<SecurityEventLogger> logger)
        {
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
        }

        /// <inheritdoc/>
        public async Task LogLoginSuccessAsync(string userEmail, string? userId = null)
        {
            var evt = CreateBaseEvent(SecurityEventType.LoginSuccess, SecurityEventSeverity.Info);
            evt.UserEmail = userEmail;
            evt.UserId = userId;
            evt.Success = true;
            evt.Description = $"User '{userEmail}' logged in successfully";

            await LogEventAsync(evt);
        }

        /// <inheritdoc/>
        public async Task LogLoginFailureAsync(string attemptedEmail, string? reason = null)
        {
            var evt = CreateBaseEvent(SecurityEventType.LoginFailure, SecurityEventSeverity.Medium);
            evt.UserEmail = attemptedEmail;
            evt.Success = false;
            evt.ErrorMessage = reason ?? "Invalid credentials";
            evt.Description = $"Failed login attempt for '{attemptedEmail}'";

            await LogEventAsync(evt);
        }

        /// <inheritdoc/>
        public async Task LogLogoutAsync(string userEmail, string? userId = null)
        {
            var evt = CreateBaseEvent(SecurityEventType.LogoutSuccess, SecurityEventSeverity.Info);
            evt.UserEmail = userEmail;
            evt.UserId = userId;
            evt.Success = true;
            evt.Description = $"User '{userEmail}' logged out";

            await LogEventAsync(evt);
        }

        /// <inheritdoc/>
        public async Task LogAccountLockoutAsync(string userEmail)
        {
            var evt = CreateBaseEvent(SecurityEventType.AccountLockout, SecurityEventSeverity.High);
            evt.UserEmail = userEmail;
            evt.Success = false;
            evt.Description = $"Account '{userEmail}' has been locked out due to multiple failed login attempts";

            await LogEventAsync(evt);
        }

        /// <inheritdoc/>
        public async Task LogTwoFactorSuccessAsync(string userEmail, string? userId = null)
        {
            var evt = CreateBaseEvent(SecurityEventType.TwoFactorSuccess, SecurityEventSeverity.Info);
            evt.UserEmail = userEmail;
            evt.UserId = userId;
            evt.Success = true;
            evt.Description = $"User '{userEmail}' completed 2FA verification";

            await LogEventAsync(evt);
        }

        /// <inheritdoc/>
        public async Task LogTwoFactorFailureAsync(string userEmail, string? reason = null)
        {
            var evt = CreateBaseEvent(SecurityEventType.TwoFactorFailure, SecurityEventSeverity.Medium);
            evt.UserEmail = userEmail;
            evt.Success = false;
            evt.ErrorMessage = reason ?? "Invalid 2FA code";
            evt.Description = $"Failed 2FA attempt for '{userEmail}'";

            await LogEventAsync(evt);
        }

        /// <inheritdoc/>
        public async Task LogTwoFactorEnabledAsync(string userEmail, string? userId = null)
        {
            var evt = CreateBaseEvent(SecurityEventType.TwoFactorEnabled, SecurityEventSeverity.Info);
            evt.UserEmail = userEmail;
            evt.UserId = userId;
            evt.Success = true;
            evt.Description = $"User '{userEmail}' enabled two-factor authentication";

            await LogEventAsync(evt);
        }

        /// <inheritdoc/>
        public async Task LogTwoFactorDisabledAsync(string userEmail, string? userId = null)
        {
            var evt = CreateBaseEvent(SecurityEventType.TwoFactorDisabled, SecurityEventSeverity.Medium);
            evt.UserEmail = userEmail;
            evt.UserId = userId;
            evt.Success = true;
            evt.Description = $"User '{userEmail}' disabled two-factor authentication";

            await LogEventAsync(evt);
        }

        /// <inheritdoc/>
        public async Task LogRecoveryCodesGeneratedAsync(string userEmail, string? userId = null)
        {
            var evt = CreateBaseEvent(SecurityEventType.RecoveryCodesGenerated, SecurityEventSeverity.Info);
            evt.UserEmail = userEmail;
            evt.UserId = userId;
            evt.Success = true;
            evt.Description = $"Recovery codes generated for user '{userEmail}'";

            await LogEventAsync(evt);
        }

        /// <inheritdoc/>
        public async Task LogRecoveryCodeUsedAsync(string userEmail, string? userId = null)
        {
            var evt = CreateBaseEvent(SecurityEventType.RecoveryCodeUsed, SecurityEventSeverity.Medium);
            evt.UserEmail = userEmail;
            evt.UserId = userId;
            evt.Success = true;
            evt.Description = $"User '{userEmail}' used a recovery code for authentication";

            await LogEventAsync(evt);
        }

        /// <inheritdoc/>
        public async Task LogPasswordChangedAsync(string userEmail, string? userId = null)
        {
            var evt = CreateBaseEvent(SecurityEventType.PasswordChanged, SecurityEventSeverity.Info);
            evt.UserEmail = userEmail;
            evt.UserId = userId;
            evt.Success = true;
            evt.Description = $"Password changed for user '{userEmail}'";

            await LogEventAsync(evt);
        }

        /// <inheritdoc/>
        public async Task LogAdminActionAsync(
            SecurityEventType eventType,
            string userEmail,
            string description,
            Dictionary<string, string>? metadata = null)
        {
            var severity = eventType switch
            {
                SecurityEventType.AdminContentDeleted or SecurityEventType.AdminUserDeleted => SecurityEventSeverity.Medium,
                _ => SecurityEventSeverity.Info
            };

            var evt = CreateBaseEvent(eventType, severity);
            evt.UserEmail = userEmail;
            evt.Success = true;
            evt.Description = description;
            evt.Metadata = metadata;

            await LogEventAsync(evt);
        }

        /// <inheritdoc/>
        public async Task LogUnauthorizedAccessAsync(string? attemptedPath = null)
        {
            var evt = CreateBaseEvent(SecurityEventType.UnauthorizedAccess, SecurityEventSeverity.Medium);
            evt.Success = false;
            evt.RequestPath = attemptedPath ?? evt.RequestPath;
            evt.Description = $"Unauthorized access attempt to '{evt.RequestPath}'";

            await LogEventAsync(evt);
        }

        /// <inheritdoc/>
        public Task LogEventAsync(SecurityEvent securityEvent)
        {
            // Use structured logging - Serilog handles forwarding to SIEM via HTTP sink
            var logLevel = securityEvent.Severity switch
            {
                SecurityEventSeverity.Info => LogLevel.Information,
                SecurityEventSeverity.Low => LogLevel.Information,
                SecurityEventSeverity.Medium => LogLevel.Warning,
                SecurityEventSeverity.High => LogLevel.Error,
                SecurityEventSeverity.Critical => LogLevel.Critical,
                _ => LogLevel.Information
            };

            _logger.Log(
                logLevel,
                "SecurityEvent: {EventType} | {Description} | User: {UserEmail} | IP: {IpAddress} | Path: {RequestPath} | Success: {Success} | Severity: {Severity} | Metadata: {@Metadata}",
                securityEvent.EventType.ToString(),
                securityEvent.Description,
                securityEvent.UserEmail,
                securityEvent.IpAddress,
                securityEvent.RequestPath,
                securityEvent.Success,
                securityEvent.Severity.ToString(),
                securityEvent.Metadata);

            return Task.CompletedTask;
        }

        private SecurityEvent CreateBaseEvent(SecurityEventType eventType, SecurityEventSeverity severity)
        {
            var httpContext = _httpContextAccessor.HttpContext;

            return new SecurityEvent
            {
                EventType = eventType,
                Severity = severity,
                IpAddress = GetClientIpAddress(httpContext),
                UserAgent = httpContext?.Request.Headers.UserAgent.ToString(),
                RequestPath = httpContext?.Request.Path.Value,
                HttpMethod = httpContext?.Request.Method
            };
        }

        private static string? GetClientIpAddress(HttpContext? httpContext)
        {
            if (httpContext == null) return null;

            // Check for forwarded headers (when behind a reverse proxy)
            var forwardedFor = httpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault();
            if (!string.IsNullOrEmpty(forwardedFor))
            {
                // X-Forwarded-For can contain multiple IPs; the first one is the client
                return forwardedFor.Split(',').First().Trim();
            }

            var realIp = httpContext.Request.Headers["X-Real-IP"].FirstOrDefault();
            if (!string.IsNullOrEmpty(realIp))
            {
                return realIp;
            }

            return httpContext.Connection.RemoteIpAddress?.ToString();
        }
    }
}
