using System.ComponentModel.DataAnnotations;

namespace TruthSocial.DTOs
{
    public class ProfileEditDto
    {
        [Required(ErrorMessage = "Họ tên không được để trống")]
        [StringLength(50)]
        public string FullName { get; set; }

        [StringLength(250)]
        public string? Bio { get; set; }

        public string? Location { get; set; }
        public string? JobTitle { get; set; }
        public string? Company { get; set; }
        [DataType(DataType.Date)]
        public DateTime? DateOfBirth { get; set; }
        public string? WebsiteUrl { get; set; }
        // Dùng IFormFile để hứng file upload
        public IFormFile? AvatarUpload { get; set; }

        public IFormFile? CoverUpload { get; set; }
    }
}
