/*
 * ILoginCooldownService.cs - Interface for login cooldown/rate limiting
 * 
 * Implements progressive delays after failed login attempts to prevent
 * brute force attacks without locking accounts (which enables DoS attacks).
 */

namespace WebApp_Portfolio.Services
{
    /// <summary>
    /// Interface for managing login cooldown/rate limiting.
    /// </summary>
    public interface ILoginCooldownService
    {
        /// <summary>
        /// Records a failed login attempt for the given identifier.
        /// </summary>
        /// <param name="identifier">Email or IP address to track.</param>
        Task RecordFailedAttemptAsync(string identifier);

        /// <summary>
        /// Records a successful login, resetting the failure count.
        /// </summary>
        /// <param name="identifier">Email or IP address to reset.</param>
        Task RecordSuccessAsync(string identifier);

        /// <summary>
        /// Gets the remaining cooldown time before the next attempt is allowed.
        /// </summary>
        /// <param name="identifier">Email or IP address to check.</param>
        /// <returns>Remaining cooldown time, or TimeSpan.Zero if no cooldown active.</returns>
        Task<TimeSpan> GetRemainingCooldownAsync(string identifier);

        /// <summary>
        /// Checks if a login attempt is currently allowed.
        /// </summary>
        /// <param name="identifier">Email or IP address to check.</param>
        /// <returns>True if attempt is allowed, false if in cooldown.</returns>
        Task<bool> IsAttemptAllowedAsync(string identifier);

        /// <summary>
        /// Gets the number of failed attempts for the given identifier.
        /// </summary>
        /// <param name="identifier">Email or IP address to check.</param>
        /// <returns>Number of failed attempts.</returns>
        Task<int> GetFailedAttemptCountAsync(string identifier);
    }
}
