namespace TruthSocial.DTOs
{
    public class NotificationViewDto
    {
        public int Id { get; set; }
        public string Content { get; set; } // "Nam đã bình luận..."
        public string Url { get; set; }     // Link nhảy tới bài viết
        public bool IsRead { get; set; }    // Để tô đậm nếu chưa đọc
        public string TimeAgo { get; set; }
        public string ActorAvatar { get; set; } // Avatar người gây ra thông báo
    }
}
