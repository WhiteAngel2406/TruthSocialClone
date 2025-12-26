using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
namespace TruthSocial.Model
{
    public class User : IdentityUser
    {
        public string? FullName { get; set; }
        public string? Bio { get; set; }
        public string? AvatarUrl { get; set; }
        public DateTime JoinedAt { get; set; } = DateTime.UtcNow;

        public string? CoverImageUrl { get; set; }

        [DataType(DataType.Date)]
        public DateTime? DateOfBirth { get; set; }

        [StringLength(100)]
        public string? Location { get; set; }

        [StringLength(100)]
        public string? JobTitle { get; set; }

        [StringLength(100)]
        public string? Company { get; set; }
        // 3. Liên kết ngoài (Website/Social)
        [Url(ErrorMessage = "Đường dẫn không hợp lệ")]
        [StringLength(200)]
        public string? WebsiteUrl { get; set; }

        // 4. Trạng thái tài khoản (Hệ thống quản lý)
        public bool IsVerified { get; set; } = false;
        public bool IsPrivate { get; set; } = false;

        public ICollection<Post> Posts { get; set; }
    }
}
