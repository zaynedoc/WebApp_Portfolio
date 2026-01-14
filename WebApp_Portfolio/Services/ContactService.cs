/*
 * ContactService.cs - Service class for ContactMessage data access
 * 
 * Handles contact form operations:
 * - Saving messages from the contact form
 * - Retrieving messages (for future admin panel)
 * 
 * FUTURE: Add email notification integration here
 */

using Microsoft.EntityFrameworkCore;
using WebApp_Portfolio.Data;
using WebApp_Portfolio.Models;

namespace WebApp_Portfolio.Services
{
    public class ContactService
    {
        private readonly ApplicationDbContext _context;

        public ContactService(ApplicationDbContext context)
        {
            _context = context;
        }

        /*
         * SubmitMessageAsync - Save a contact form submission to the database
         * Returns the saved message with its generated ID
         * 
         * FUTURE: Add email notification here:
         *   await _emailService.SendNotificationAsync(message);
         */
        public async Task<ContactMessage> SubmitMessageAsync(ContactMessage message)
        {
            message.SubmittedAt = DateTime.UtcNow;
            message.IsRead = false;
            
            _context.ContactMessages.Add(message);
            await _context.SaveChangesAsync();
            
            return message;
        }

        /*
         * GetAllMessagesAsync - Get all contact messages (for admin panel)
         * Sorted by submission date, newest first
         */
        public async Task<List<ContactMessage>> GetAllMessagesAsync()
        {
            return await _context.ContactMessages
                .OrderByDescending(m => m.SubmittedAt)
                .ToListAsync();
        }

        /*
         * GetUnreadMessagesAsync - Get only unread messages
         */
        public async Task<List<ContactMessage>> GetUnreadMessagesAsync()
        {
            return await _context.ContactMessages
                .Where(m => !m.IsRead)
                .OrderByDescending(m => m.SubmittedAt)
                .ToListAsync();
        }

        /*
         * GetUnreadCountAsync - Get count of unread messages (for badge display)
         */
        public async Task<int> GetUnreadCountAsync()
        {
            return await _context.ContactMessages
                .CountAsync(m => !m.IsRead);
        }

        /*
         * MarkAsReadAsync - Mark a message as read
         */
        public async Task MarkAsReadAsync(int id)
        {
            var message = await _context.ContactMessages.FindAsync(id);
            if (message != null)
            {
                message.IsRead = true;
                await _context.SaveChangesAsync();
            }
        }

        /*
         * DeleteMessageAsync - Delete a message
         */
        public async Task DeleteMessageAsync(int id)
        {
            var message = await _context.ContactMessages.FindAsync(id);
            if (message != null)
            {
                _context.ContactMessages.Remove(message);
                await _context.SaveChangesAsync();
            }
        }

        /*
         * MarkAsImportantAsync - Toggle the important status of a message
         */
        public async Task MarkAsImportantAsync(int id, bool isImportant)
        {
            var message = await _context.ContactMessages.FindAsync(id);
            if (message != null)
            {
                message.IsImportant = isImportant;
                await _context.SaveChangesAsync();
            }
        }

        /*
         * GetMessageByIdAsync - Get a single message by ID
         */
        public async Task<ContactMessage?> GetMessageByIdAsync(int id)
        {
            return await _context.ContactMessages.FindAsync(id);
        }

        /*
         * GetImportantMessagesAsync - Get all messages marked as important
         */
        public async Task<List<ContactMessage>> GetImportantMessagesAsync()
        {
            return await _context.ContactMessages
                .Where(m => m.IsImportant)
                .OrderByDescending(m => m.SubmittedAt)
                .ToListAsync();
        }
    }
}
