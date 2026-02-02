/*
 * SecurityEvent.cs - Model class representing a security event
 * 
 * Used to send security-related events to the SIEM system for
 * monitoring, analysis, and alerting purposes.
 */

using System.Text.Json.Serialization;

namespace WebApp_Portfolio.Models
{
    /// <summary>
    /// Represents a security event to be sent to the SIEM system.
    /// </summary>
    public class SecurityEvent
    {
        /// <summary>
        /// Unique identifier for the event.
        /// </summary>
        public string EventId { get; set; } = Guid.NewGuid().ToString();

        /// <summary>
        /// UTC timestamp when the event occurred.
        /// </summary>
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Type of security event (e.g., LoginSuccess, LoginFailure, AccountLockout).
        /// </summary>
        public SecurityEventType EventType { get; set; }

        /// <summary>
        /// Severity level of the event.
        /// </summary>
        public SecurityEventSeverity Severity { get; set; }

        /// <summary>
        /// Source application that generated the event.
        /// </summary>
        public string Source { get; set; } = "WebApp_Portfolio";

        /// <summary>
        /// User identifier (email or username) associated with the event.
        /// </summary>
        public string? UserId { get; set; }

        /// <summary>
        /// User's email address if available.
        /// </summary>
        public string? UserEmail { get; set; }

        /// <summary>
        /// IP address of the client that triggered the event.
        /// </summary>
        public string? IpAddress { get; set; }

        /// <summary>
        /// User agent string from the client's browser.
        /// </summary>
        public string? UserAgent { get; set; }

        /// <summary>
        /// The URL or endpoint where the event occurred.
        /// </summary>
        public string? RequestPath { get; set; }

        /// <summary>
        /// HTTP method used (GET, POST, etc.).
        /// </summary>
        public string? HttpMethod { get; set; }

        /// <summary>
        /// Human-readable description of the event.
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// Additional metadata as key-value pairs.
        /// </summary>
        public Dictionary<string, string>? Metadata { get; set; }

        /// <summary>
        /// Whether the action was successful.
        /// </summary>
        public bool? Success { get; set; }

        /// <summary>
        /// Error message if the action failed.
        /// </summary>
        public string? ErrorMessage { get; set; }
    }

    /// <summary>
    /// Types of security events that can be logged.
    /// </summary>
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum SecurityEventType
    {
        // Authentication Events
        LoginSuccess,
        LoginFailure,
        LoginCooldownTriggered,
        LogoutSuccess,
        AccountLockout,
        AccountUnlocked,
        PasswordChanged,
        PasswordResetRequested,
        PasswordResetCompleted,

        // Two-Factor Authentication Events
        TwoFactorEnabled,
        TwoFactorDisabled,
        TwoFactorSuccess,
        TwoFactorFailure,
        RecoveryCodeUsed,
        RecoveryCodesGenerated,

        // Admin Actions
        AdminUserCreated,
        AdminUserDeleted,
        AdminUserModified,
        AdminContentCreated,
        AdminContentModified,
        AdminContentDeleted,

        // Access Events
        UnauthorizedAccess,
        ForbiddenAccess,
        SuspiciousActivity,

        // Session Events
        SessionCreated,
        SessionExpired,
        SessionTerminated,

        // General Events
        ConfigurationChanged,
        SystemError
    }

    /// <summary>
    /// Severity levels for security events.
    /// </summary>
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum SecurityEventSeverity
    {
        /// <summary>
        /// Informational event, no action required.
        /// </summary>
        Info,

        /// <summary>
        /// Low severity, may warrant monitoring.
        /// </summary>
        Low,

        /// <summary>
        /// Medium severity, should be reviewed.
        /// </summary>
        Medium,

        /// <summary>
        /// High severity, requires attention.
        /// </summary>
        High,

        /// <summary>
        /// Critical severity, immediate action required.
        /// </summary>
        Critical
    }
}
