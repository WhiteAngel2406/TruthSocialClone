using System.ComponentModel.DataAnnotations;

namespace TruthSocial.DTOs
{
    public class UserEditDto
    {
        [Required(ErrorMessage = "Tên không được để trống")]
        [StringLength(50)]
        public string FullName { get; set; }

        [StringLength(200)]
        public string Bio { get; set; }

        public string Location { get; set; }
        public string WebsiteUrl { get; set; }

        [DataType(DataType.Date)]
        public DateTime? DateOfBirth { get; set; }
    }
}
