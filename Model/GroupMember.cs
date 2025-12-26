using System.ComponentModel.DataAnnotations.Schema;
using TruthSocial.Enum;
namespace TruthSocial.Model
{
    public class GroupMember
    {
        public int Id { get; set; }
        public int GroupId { get; set; }
        [ForeignKey("GroupId")]
        public Group Group { get; set; }

        public string UserId { get; set; }
        [ForeignKey("UserId")]
        public User User { get; set; }

        public GroupRole Role { get; set; } = GroupRole.Member; // Mặc định là member
        public DateTime JoinedAt { get; set; } = DateTime.UtcNow;
    }
}