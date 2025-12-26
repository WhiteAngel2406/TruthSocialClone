using System.ComponentModel.DataAnnotations;

namespace TruthSocial.DTOs
{
    public class CommentCreateDto
    {
        [Required]
        public string Content { get; set; }

        [Required]
        public int PostId { get; set; } // Comment vào bài nào
    }
}
