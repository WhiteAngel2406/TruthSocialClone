using System.ComponentModel.DataAnnotations.Schema;
using TruthSocial.Enum;

namespace TruthSocial.Model
{
    public class Reaction
    {
        // Khóa ngoại Post
        public int PostId { get; set; }
        [ForeignKey("PostId")]
        public Post Post { get; set; }

        // Khóa ngoại User
        public string UserId { get; set; }
        [ForeignKey("UserId")]
        public User User { get; set; }

        // Loại biểu cảm (Lưu dưới dạng số int trong DB)
        public ReactionType Type { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
