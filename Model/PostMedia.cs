using System.ComponentModel.DataAnnotations.Schema;
using TruthSocial.Enum;
namespace TruthSocial.Model
{
    public class PostMedia
    {
        public int Id { get; set; }

        public string MediaUrl { get; set; } // Link file
        public MediaType Type { get; set; } // Ảnh hay Video?

        public int PostId { get; set; }
        [ForeignKey("PostId")]
        public Post Post { get; set; }
    }
}
