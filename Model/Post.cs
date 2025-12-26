using System.ComponentModel.DataAnnotations.Schema;

namespace TruthSocial.Model
{
    public class Post
    {
        public int Id { get; set; } // Tự động là Primary Key
        public string Content { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Khóa ngoại (Foreign Key) liên kết với User
        public string UserId { get; set; } // Id của IdentityUser là string

        // Navigation Property: Để truy xuất ngược lại thông tin người đăng
        public User User { get; set; }
        public int? GroupId { get; set; }
        public int TotalReactions { get; set; } = 0;
        public int TotalComments { get; set; } = 0;
        public int ShareCount { get; set; } = 0;
        [ForeignKey("GroupId")]
        public Group? Group { get; set; }
        public int? OriginalPostId { get; set; }
        [ForeignKey("OriginalPostId")]
        public Post? OriginalPost { get; set; }
        public ICollection<Comment> Comments { get; set; }
        public ICollection<PostMedia> Medias { get; set; }
        public ICollection<Reaction> Reactions { get; set; }
    }
}
