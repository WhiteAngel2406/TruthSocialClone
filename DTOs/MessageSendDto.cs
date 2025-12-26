using System.ComponentModel.DataAnnotations;

namespace TruthSocial.DTOs
{
    public class MessageSendDto
    {
        [Required]
        public string Content { get; set; }

        public string? ReceiverId { get; set; } // Nếu chat 1-1
        public int? GroupId { get; set; }      // Nếu chat nhóm
    }
}
