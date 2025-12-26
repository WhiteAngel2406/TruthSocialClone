namespace TruthSocial.Model
{
    public class UserFollow
    {
        // Người đi theo dõi (Follower)
        public string ObserverId { get; set; }
        public User Observer { get; set; }

        // Người được theo dõi (Target)
        public string TargetId { get; set; }
        public User Target { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
