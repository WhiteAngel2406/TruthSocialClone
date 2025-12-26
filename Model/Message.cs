using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace TruthSocial.Model
{
    public class Message
    {
        public int Id { get; set; }

        [Required]
        public string Content { get; set; } // Nội dung tin nhắn

        public DateTime SentAt { get; set; } = DateTime.UtcNow;

        public bool IsRead { get; set; } = false; // Đã xem chưa (chủ yếu dùng cho chat 1-1)

        // --- NGƯỜI GỬI (Luôn phải có) ---
        public string SenderId { get; set; }
        [ForeignKey("SenderId")]
        public User Sender { get; set; }

        // --- TRƯỜNG HỢP 1: CHAT 1-1 (Direct Message) ---
        // Người nhận (Có thể null nếu đây là chat nhóm)
        public string? ReceiverId { get; set; }
        [ForeignKey("ReceiverId")]
        public User? Receiver { get; set; }

        // --- TRƯỜNG HỢP 2: CHAT NHÓM (Group Chat) ---
        // Nhóm nhận (Có thể null nếu đây là chat 1-1)
        public int? GroupId { get; set; }
        [ForeignKey("GroupId")]
        public Group? Group { get; set; }
    }
}
