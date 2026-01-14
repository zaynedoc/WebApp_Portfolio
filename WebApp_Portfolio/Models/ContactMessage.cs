/*
 * ContactMessage.cs - Model for storing contact form submissions
 * 
 * When visitors fill out the contact form, their message is saved to the database.
 * Messages can be marked as read, important, or replied.
 */

using System.ComponentModel.DataAnnotations;

namespace WebApp_Portfolio.Models
{
    public class ContactMessage
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Please enter your name")]
        [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter your email")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address")]
        [StringLength(200, ErrorMessage = "Email cannot exceed 200 characters")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter your message")]
        [StringLength(5000, ErrorMessage = "Message cannot exceed 5000 characters")]
        public string Message { get; set; } = string.Empty;

        public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;

        public bool IsRead { get; set; } = false;

        public bool IsImportant { get; set; } = false;

        public bool IsReplied { get; set; } = false;

        [StringLength(50)]
        public string? IpAddress { get; set; }

        [StringLength(1000)]
        public string? Notes { get; set; }

        public string GetFormattedDate()
        {
            return SubmittedAt.ToString("MMMM d, yyyy 'at' h:mm tt");
        }

        public string GetShortDate()
        {
            return SubmittedAt.ToString("MMM d, yyyy");
        }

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