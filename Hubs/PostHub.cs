using Microsoft.AspNetCore.SignalR;
using TruthSocial.Model;

namespace TruthSocial.Hubs
{
    public class PostHub : Hub
    {
        private readonly TruthSocialDbContext _context;
        public PostHub(TruthSocialDbContext context)
        {
            _context = context;
        }
        public async Task JoinGroupChannel(string groupId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, $"Group_{groupId}");
        }
        public async Task LeaveGroupChannel(string groupId)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"Group_{groupId}");
        }
        public async Task SendNotification(string receiverId, string message)
        {
            // Clients.User(userId): Chỉ gửi tín hiệu cho user có ID này
            await Clients.User(receiverId).SendAsync("ReceiveNotification", message);
        }
        public async Task SendPrivateMessage(string receiverId, string messageContent)
        {
            var senderId = Context.UserIdentifier;
            var sender = await _context.Users.FindAsync(senderId);
            var senderName = sender != null ? sender.FullName : "Người dùng ẩn danh";
            var msg = new Message
            {
                SenderId = senderId,
                ReceiverId = receiverId,
                Content = messageContent,
                SentAt = DateTime.UtcNow,
                IsRead = false
            };
            _context.Messages.Add(msg);
            await _context.SaveChangesAsync();
            await Clients.User(receiverId).SendAsync("ReceivePrivateMessage", senderId, senderName, messageContent);
            await Clients.User(senderId).SendAsync("ReceivePrivateMessage", senderId, senderName, messageContent);
        }
        public async Task SendGroupMessage(int groupId, string messageContent)
        {
            var senderId = Context.UserIdentifier;

            // Lưu vào DB
            var msg = new Message
            {
                SenderId = senderId,
                GroupId = groupId, // Lưu ID nhóm thay vì ReceiverId
                Content = messageContent,
                SentAt = DateTime.UtcNow
            };
            _context.Messages.Add(msg);
            await _context.SaveChangesAsync();


            await Clients.Group($"Group_{groupId}").SendAsync("ReceiveGroupMessage", senderId, messageContent, groupId);
        }
    }
}
