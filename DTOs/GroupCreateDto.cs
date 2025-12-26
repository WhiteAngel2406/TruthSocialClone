using System.ComponentModel.DataAnnotations;

namespace TruthSocial.DTOs
{
    public class GroupCreateDto
    {
        [Required(ErrorMessage = "Tên nhóm không được để trống")]
        [StringLength(100)]
        public string Name { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

        public bool IsPrivate { get; set; } = false;

        // Có thể thêm IFormFile CoverImage nếu muốn upload ảnh bìa lúc tạo luôn
    }
}
