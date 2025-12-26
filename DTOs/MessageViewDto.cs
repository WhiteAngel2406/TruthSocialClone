namespace TruthSocial.DTOs
{
    public class MessageViewDto
    {
        public int Id { get; set; }
        public string Content { get; set; }
        public string SentAt { get; set; } // Dạng "10:30 PM"

        public string SenderId { get; set; }
        public string SenderName { get; set; }
        public string SenderAvatar { get; set; }

        public bool IsMine { get; set; } // Quan trọng: True nếu là tin của tôi
    }
}
