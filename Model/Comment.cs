using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace TruthSocial.Model
{
    public class Comment
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Nội dung bình luận không được để trống")]
        [StringLength(500, ErrorMessage = "Bình luận không được quá 500 ký tự")]
        public string Content { get; set; }
        public string? ImageUrl { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // --- Mối quan hệ 1: Ai là người bình luận? ---
        // Khóa ngoại liên kết với bảng User
        public string UserId { get; set; }

        // Navigation property: Giúp bạn lấy được tên, avatar của người comment dễ dàng
        // Ví dụ: comment.User.FullName
        [ForeignKey("UserId")]
        public User User { get; set; }

        // --- Mối quan hệ 2: Bình luận thuộc bài viết nào? ---
        // Khóa ngoại liên kết với bảng Post
        public int PostId { get; set; }

        // Navigation property: Giúp hệ thống hiểu comment này thuộc Post nào
        [ForeignKey("PostId")]
        public Post Post { get; set; }
        // Hỗ trợ trả lời (Reply) - Self Referencing
        public int? ParentCommentId { get; set; }
        [ForeignKey("ParentCommentId")]
        public Comment? ParentComment { get; set; }
        public ICollection<Comment> Replies { get; set; } // Danh sách câu trả lời

        // Hỗ trợ thả tim bình luận
        public ICollection<CommentReaction> Reactions;
    }
}