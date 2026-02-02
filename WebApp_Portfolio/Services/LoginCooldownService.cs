/*
 * LoginCooldownService.cs - In-memory login cooldown/rate limiting service
 * 
 * Implements progressive delays after failed login attempts:
 * - 1-2 failures: No delay
 * - 3 failures: 30 second cooldown
 * - 4 failures: 1 minute cooldown
 * - 5 failures: 5 minute cooldown
 * - 6+ failures: 5 minute cooldown (caps at 5 minutes)
 * 
 * Uses in-memory storage with automatic cleanup. For distributed deployments,
 * consider using Redis or a database-backed implementation.
 */

using System.Collections.Concurrent;

namespace WebApp_Portfolio.Services
{
    /// <summary>
    /// In-memory implementation of login cooldown service with progressive delays.
    /// </summary>
    public class LoginCooldownService : ILoginCooldownService, IDisposable
    {
        private readonly ConcurrentDictionary<string, LoginAttemptInfo> _attempts = new();
        private readonly ILogger<LoginCooldownService> _logger;
        private readonly Timer _cleanupTimer;

        // Cooldown configuration (could be moved to appsettings)
        private static readonly TimeSpan[] CooldownTiers = new[]
        {
            TimeSpan.Zero,                    // 1 failure - no delay
            TimeSpan.Zero,                    // 2 failures - no delay
            TimeSpan.FromSeconds(30),         // 3 failures - 30 seconds
            TimeSpan.FromMinutes(1),          // 4 failures - 1 minute
            TimeSpan.FromMinutes(5),          // 5+ failures - 5 minutes (max)
        };

        private static readonly TimeSpan AttemptExpirationTime = TimeSpan.FromMinutes(30);
        private static readonly TimeSpan CleanupInterval = TimeSpan.FromMinutes(5);

        public LoginCooldownService(ILogger<LoginCooldownService> logger)
        {
            _logger = logger;
            
            // Periodic cleanup of expired entries
            _cleanupTimer = new Timer(CleanupExpiredEntries, null, CleanupInterval, CleanupInterval);
        }

        /// <inheritdoc/>
        public Task RecordFailedAttemptAsync(string identifier)
        {
            var normalizedId = NormalizeIdentifier(identifier);
            
            _attempts.AddOrUpdate(
                normalizedId,
                _ => new LoginAttemptInfo 
                { 
                    FailedAttempts = 1, 
                    LastAttemptTime = DateTime.UtcNow 
                },
                (_, existing) =>
                {
                    existing.FailedAttempts++;
                    existing.LastAttemptTime = DateTime.UtcNow;
                    return existing;
                });

            var info = _attempts[normalizedId];
            _logger.LogWarning(
                "Failed login attempt #{Count} for {Identifier}. Next cooldown: {Cooldown}",
                info.FailedAttempts,
                MaskIdentifier(identifier),
                GetCooldownForAttemptCount(info.FailedAttempts));

            return Task.CompletedTask;
        }

        /// <inheritdoc/>
        public Task RecordSuccessAsync(string identifier)
        {
            var normalizedId = NormalizeIdentifier(identifier);
            
            if (_attempts.TryRemove(normalizedId, out var removed))
            {
                _logger.LogInformation(
                    "Successful login for {Identifier}, cleared {Count} failed attempts",
                    MaskIdentifier(identifier),
                    removed.FailedAttempts);
            }

            return Task.CompletedTask;
        }

        /// <inheritdoc/>
        public Task<TimeSpan> GetRemainingCooldownAsync(string identifier)
        {
            var normalizedId = NormalizeIdentifier(identifier);

            if (!_attempts.TryGetValue(normalizedId, out var info))
            {
                return Task.FromResult(TimeSpan.Zero);
            }

            var cooldown = GetCooldownForAttemptCount(info.FailedAttempts);
            if (cooldown == TimeSpan.Zero)
            {
                return Task.FromResult(TimeSpan.Zero);
            }

            var elapsed = DateTime.UtcNow - info.LastAttemptTime;
            var remaining = cooldown - elapsed;

            return Task.FromResult(remaining > TimeSpan.Zero ? remaining : TimeSpan.Zero);
        }

        /// <inheritdoc/>
        public async Task<bool> IsAttemptAllowedAsync(string identifier)
        {
            var remaining = await GetRemainingCooldownAsync(identifier);
            return remaining == TimeSpan.Zero;
        }

        /// <inheritdoc/>
        public Task<int> GetFailedAttemptCountAsync(string identifier)
        {
            var normalizedId = NormalizeIdentifier(identifier);

            if (_attempts.TryGetValue(normalizedId, out var info))
            {
                return Task.FromResult(info.FailedAttempts);
            }

            return Task.FromResult(0);
        }

        private static TimeSpan GetCooldownForAttemptCount(int attempts)
        {
            if (attempts <= 0) return TimeSpan.Zero;
            
            var index = Math.Min(attempts - 1, CooldownTiers.Length - 1);
            return CooldownTiers[index];
        }

        private static string NormalizeIdentifier(string identifier)
        {
            return identifier.ToLowerInvariant().Trim();
        }

        private static string MaskIdentifier(string identifier)
        {
            if (string.IsNullOrEmpty(identifier)) return "[empty]";
            
            if (identifier.Contains('@'))
            {
                // Email - mask the local part
                var parts = identifier.Split('@');
                if (parts[0].Length <= 2) return $"**@{parts[1]}";
                return $"{parts[0][0]}***{parts[0][^1]}@{parts[1]}";
            }
            
            // IP address or other - show first and last segments
            if (identifier.Length <= 4) return "****";
            return $"{identifier[..2]}***{identifier[^2..]}";
        }

        private void CleanupExpiredEntries(object? state)
        {
            var expiredBefore = DateTime.UtcNow - AttemptExpirationTime;
            var expiredKeys = _attempts
                .Where(kvp => kvp.Value.LastAttemptTime < expiredBefore)
                .Select(kvp => kvp.Key)
                .ToList();

            foreach (var key in expiredKeys)
            {
                _attempts.TryRemove(key, out _);
            }

            if (expiredKeys.Count > 0)
            {
                _logger.LogDebug("Cleaned up {Count} expired login attempt records", expiredKeys.Count);
            }
        }

        public void Dispose()
        {
            _cleanupTimer?.Dispose();
        }

        private class LoginAttemptInfo
        {
            public int FailedAttempts { get; set; }
            public DateTime LastAttemptTime { get; set; }
        }
    }
}
