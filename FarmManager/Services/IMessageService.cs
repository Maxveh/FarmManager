using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FarmManager.Data;
using FarmManager.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;

namespace FarmManager.Utility
{
    public interface IMessageService
    {
        Task<Message> SendMessage(string senderId, string receiverId, string subject, string content, Dictionary<string, string> metadata = null);
        Task<IEnumerable<Message>> GetMessagesForUser(string userId);
        Task<int> GetUnreadMessageCount(string userId);
        Task MarkMessageAsRead(int messageId);
        Task<Message> GetMessageById(int id);
    }

   

    public class MessageService : IMessageService
    {
        private readonly ApplicationDbContext _context;

        public MessageService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Message> SendMessage(string senderId, string receiverId, string subject, string content, Dictionary<string, string> metadata = null)
        {
            var message = new Message
            {
                SenderId = senderId,
                ReceiverId = receiverId,
                Subject = subject,
                Content = content,
                SentDate = DateTime.Now,
                IsRead = false,
                Metadata = metadata != null ? System.Text.Json.JsonSerializer.Serialize(metadata) : null
            };
            _context.Messages.Add(message);
            await _context.SaveChangesAsync();
            return message;
        }

        public async Task<IEnumerable<Message>> GetMessagesForUser(string userId)
        {
            return await _context.Messages
                .Where(m => m.ReceiverId == userId)
                 .Include(m => m.Sender) // Eager loading the Sender
                .OrderByDescending(m => m.SentDate)
                .ToListAsync();
        }
        public async Task<Message> GetMessageById(int id)
        {
            return await _context.Messages
                .Include(m => m.Sender)
                .FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task<int> GetUnreadMessageCount(string userId)
        {
            return await _context.Messages
                .CountAsync(m => m.ReceiverId == userId && !m.IsRead);
        }

        public async Task MarkMessageAsRead(int messageId)
        {
            var message = await _context.Messages.FindAsync(messageId);
            if (message != null)
            {
                message.IsRead = true;
                await _context.SaveChangesAsync();
            }
        }
    }
}
