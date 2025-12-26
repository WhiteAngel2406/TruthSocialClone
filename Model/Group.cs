using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace TruthSocial.Model
{
    public class Group
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; } // Tên nhóm (Vd: Hội yêu mèo)

        [StringLength(500)]
        public string? Description { get; set; }

        public string? CoverImageUrl { get; set; } // Ảnh bìa nhóm

        public bool IsPrivate { get; set; } = false; // Công khai hay Riêng tư?

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Ai là người tạo nhóm ban đầu?
        public string CreatorId { get; set; }
        [ForeignKey("CreatorId")]
        public User Creator { get; set; }

        // Navigation Properties
        public ICollection<GroupMember> Members { get; set; } // Danh sách thành viên
        public ICollection<Post> Posts { get; set; } // Các bài viết trong nhóm
    }
}
