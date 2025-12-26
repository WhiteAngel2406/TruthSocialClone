namespace TruthSocial.DTOs
{
    public class CommentViewDto
    {
        public int Id { get; set; }
        public string Content { get; set; }
        public int? ParentId { get; set; }
        public string TimeAgo { get; set; } // Ví dụ: "1 phút trước"
        public DateTime CreatedAt { get; set; }
        public string? ImageUrl { get; set; }
        // Thông tin người comment (Flattening - Làm phẳng)
        public string UserId { get; set; }
        public string UserName { get; set; }
        public string UserAvatar { get; set; }
        public int LikeCount { get; set; }
        public bool IsLikedByMe { get; set; }
    }
}
