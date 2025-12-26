namespace TruthSocial.DTOs
{
    public class UserPublicProfileDto
    {
        public string Id { get; set; }
        public string FullName { get; set; }
        public string UserName { get; set; }
        public string Location { get; set; }
        public string AvatarUrl { get; set; }
        public string Bio { get; set; }
        public DateTime JoinedAt { get; set; }
        public string CoverImageUrl { get; set; }
        public int FollowersCount { get; set; }
        public int FollowingCount { get; set; }
        public bool IsFollowedByMe { get; set; }
        public string? JobTitle { get; set; }
        public string? Company { get; set; }
        public string? WebsiteUrl { get; set; }
        public DateTime? DateOfBirth { get; set; }
    }
}
