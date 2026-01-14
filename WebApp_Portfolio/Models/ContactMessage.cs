/*
 * ContactMessage.cs - Model for storing contact form submissions
 * 
 * PURPOSE:
 * When visitors fill out the contact form, their message is saved to the database.
 * This provides:
 * - Permanent record of all inquiries
 * - Ability to track read/unread status
 * - Admin panel for managing messages (future feature)
 * - Backup in case email delivery fails
 * 
 * WORKFLOW:
 * 1. Visitor fills out contact form
 * 2. Message is saved to database
 * 3. (Optional) Email notification sent to you
 * 4. You can view messages in admin panel or directly in database
 */

using System.ComponentModel.DataAnnotations;

namespace WebApp_Portfolio.Models
{
    public class ContactMessage
    {
        /*
         * PRIMARY KEY
         * Auto-incrementing ID for each message.
         */
        public int Id { get; set; }

        /*
         * NAME - Visitor's name
         * 
         * How they want to be addressed in your reply.
         */
        [Required(ErrorMessage = "Please enter your name")]
        [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
        public string Name { get; set; } = string.Empty;

        /*
         * EMAIL - Visitor's email address
         * 
         * How you'll reply to them.
         * [EmailAddress] attribute validates the format.
         */
        [Required(ErrorMessage = "Please enter your email")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address")]
        [StringLength(200, ErrorMessage = "Email cannot exceed 200 characters")]
        public string Email { get; set; } = string.Empty;

        /*
         * MESSAGE - The actual message content
         * 
         * The main content of their inquiry.
         * 5000 character limit prevents abuse while allowing detailed messages.
         */
        [Required(ErrorMessage = "Please enter your message")]
        [StringLength(5000, ErrorMessage = "Message cannot exceed 5000 characters")]
        public string Message { get; set; } = string.Empty;

        /*
         * SUBMITTED AT - When the message was sent
         * 
         * Automatically set when the message is saved.
         * Used for sorting (newest first) and tracking.
         */
        public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;

        /*
         * IS READ - Has the message been viewed?
         * 
         * false = New/unread message (show notification badge)
         * true = Already read
         * 
         * Useful for tracking which messages need attention.
         */
        public bool IsRead { get; set; } = false;

        /*
         * IS IMPORTANT - Has the message been marked as important?
         * 
         * Allows you to flag important messages for follow-up.
         */
        public bool IsImportant { get; set; } = false;

        /*
         * IS REPLIED - Have you responded to this message?
         * 
         * Helps track which messages still need a response.
         * Can be set manually after you reply via email.
         */
        public bool IsReplied { get; set; } = false;

        /*
         * IP ADDRESS - For spam prevention and security
         * 
         * Optional - stores the visitor's IP address.
         * Useful for:
         * - Identifying spam patterns
         * - Rate limiting (prevent flooding)
         * - Security auditing
         * 
         * Note: Consider privacy regulations (GDPR) when storing IPs.
         */
        [StringLength(50)]
        public string? IpAddress { get; set; }

        /*
         * NOTES - Admin notes about the message
         * 
         * A place for you to add notes about the inquiry.
         * Example: "Replied on 1/20/2025 - offered consultation call"
         */
        [StringLength(1000)]
        public string? Notes { get; set; }

        /*
         * HELPER METHODS
         */

        /// <summary>
        /// Formats the submission date for display.
        /// Example: "January 15, 2025 at 3:30 PM"
        /// </summary>
        public string GetFormattedDate()
        {
            return SubmittedAt.ToString("MMMM d, yyyy 'at' h:mm tt");
        }

        /// <summary>
        /// Returns a short version of the date for listings.
        /// Example: "Jan 15, 2025"
        /// </summary>
        public string GetShortDate()
        {
            return SubmittedAt.ToString("MMM d, yyyy");
        }

        /// <summary>
        /// Returns how long ago the message was sent.
        /// Examples: "Just now", "5 minutes ago", "2 days ago"
        /// </summary>
        public string GetRelativeTime()
        {
            var timeSpan = DateTime.UtcNow - SubmittedAt;

            if (timeSpan.TotalMinutes < 1)
                return "Just now";
            if (timeSpan.TotalMinutes < 60)
                return $"{(int)timeSpan.TotalMinutes} minutes ago";
            if (timeSpan.TotalHours < 24)
                return $"{(int)timeSpan.TotalHours} hours ago";
            if (timeSpan.TotalDays < 7)
                return $"{(int)timeSpan.TotalDays} days ago";
            if (timeSpan.TotalDays < 30)
                return $"{(int)(timeSpan.TotalDays / 7)} weeks ago";

            return GetShortDate();
        }

        /// <summary>
        /// Returns a truncated preview of the message for listings.
        /// </summary>
        public string GetPreview(int maxLength = 100)
        {
            if (string.IsNullOrWhiteSpace(Message))
                return string.Empty;

            if (Message.Length <= maxLength)
                return Message;

            return Message.Substring(0, maxLength).TrimEnd() + "...";
        }
    }
}
