/*
 * ISecurityEventLogger.cs - Interface for security event logging
 * 
 * Provides a convenient API for logging security events with
 * automatic context extraction (IP, user agent, etc.).
 */

using WebApp_Portfolio.Models;

namespace WebApp_Portfolio.Services
{
    /// <summary>
    /// Interface for logging security events with automatic context extraction.
    /// </summary>
    public interface ISecurityEventLogger
    {
        /// <summary>
        /// Logs a successful login event.
        /// </summary>
        Task LogLoginSuccessAsync(string userEmail, string? userId = null);

        /// <summary>
        /// Logs a failed login attempt.
        /// </summary>
        Task LogLoginFailureAsync(string attemptedEmail, string? reason = null);

        /// <summary>
        /// Logs a successful logout.
        /// </summary>
        Task LogLogoutAsync(string userEmail, string? userId = null);

        /// <summary>
        /// Logs an account lockout event.
        /// </summary>
        Task LogAccountLockoutAsync(string userEmail);

        /// <summary>
        /// Logs a successful 2FA verification.
        /// </summary>
        Task LogTwoFactorSuccessAsync(string userEmail, string? userId = null);

        /// <summary>
        /// Logs a failed 2FA attempt.
        /// </summary>
        Task LogTwoFactorFailureAsync(string userEmail, string? reason = null);

        /// <summary>
        /// Logs 2FA being enabled for an account.
        /// </summary>
        Task LogTwoFactorEnabledAsync(string userEmail, string? userId = null);

        /// <summary>
        /// Logs 2FA being disabled for an account.
        /// </summary>
        Task LogTwoFactorDisabledAsync(string userEmail, string? userId = null);

        /// <summary>
        /// Logs recovery codes being generated.
        /// </summary>
        Task LogRecoveryCodesGeneratedAsync(string userEmail, string? userId = null);

        /// <summary>
        /// Logs a recovery code being used.
        /// </summary>
        Task LogRecoveryCodeUsedAsync(string userEmail, string? userId = null);

        /// <summary>
        /// Logs a password change.
        /// </summary>
        Task LogPasswordChangedAsync(string userEmail, string? userId = null);

        /// <summary>
        /// Logs an admin action (create, update, delete operations).
        /// </summary>
        Task LogAdminActionAsync(
            SecurityEventType eventType,
            string userEmail,
            string description,
            Dictionary<string, string>? metadata = null);

        /// <summary>
        /// Logs an unauthorized access attempt.
        /// </summary>
        Task LogUnauthorizedAccessAsync(string? attemptedPath = null);

        /// <summary>
        /// Logs a custom security event.
        /// </summary>
        Task LogEventAsync(SecurityEvent securityEvent);
    }
}
