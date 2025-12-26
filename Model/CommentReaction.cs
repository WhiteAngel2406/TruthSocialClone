using System.ComponentModel.DataAnnotations;
using TruthSocial.Enum;

namespace TruthSocial.Model
{
    public class CommentReaction
    {
        [Key]
        public int Id { get; set; }
        public int CommentId { get; set; }
        public Comment Comment { get; set; }
        public string UserId { get; set; }
        public User User { get; set; }
        public ReactionType Type { get; set; }
    }
}
