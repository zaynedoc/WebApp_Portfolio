/*
 * ContactService.cs - Service class for ContactMessage data access
 * 
 * Handles contact form operations including saving messages and
 * retrieving them for the admin panel.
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

        public async Task<ContactMessage> SubmitMessageAsync(ContactMessage message)
        {
            message.SubmittedAt = DateTime.UtcNow;
            message.IsRead = false;
            
            _context.ContactMessages.Add(message);
            await _context.SaveChangesAsync();
            
            return message;
        }

        public async Task<List<ContactMessage>> GetAllMessagesAsync()
        {
            return await _context.ContactMessages
                .OrderByDescending(m => m.SubmittedAt)
                .ToListAsync();
        }

        public async Task<List<ContactMessage>> GetUnreadMessagesAsync()
        {
            return await _context.ContactMessages
                .Where(m => !m.IsRead)
                .OrderByDescending(m => m.SubmittedAt)
                .ToListAsync();
        }

        public async Task<int> GetUnreadCountAsync()
        {
            return await _context.ContactMessages
                .CountAsync(m => !m.IsRead);
        }

        public async Task MarkAsReadAsync(int id)
        {
            var message = await _context.ContactMessages.FindAsync(id);
            if (message != null)
            {
                message.IsRead = true;
                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteMessageAsync(int id)
        {
            var message = await _context.ContactMessages.FindAsync(id);
            if (message != null)
            {
                _context.ContactMessages.Remove(message);
                await _context.SaveChangesAsync();
            }
        }

        public async Task MarkAsImportantAsync(int id, bool isImportant)
        {
            var message = await _context.ContactMessages.FindAsync(id);
            if (message != null)
            {
                message.IsImportant = isImportant;
                await _context.SaveChangesAsync();
            }
        }

        public async Task<ContactMessage?> GetMessageByIdAsync(int id)
        {
            return await _context.ContactMessages.FindAsync(id);
        }

        public async Task<List<ContactMessage>> GetImportantMessagesAsync()
        {
            return await _context.ContactMessages
                .Where(m => m.IsImportant)
                .OrderByDescending(m => m.SubmittedAt)
                .ToListAsync();
        }
    }
}