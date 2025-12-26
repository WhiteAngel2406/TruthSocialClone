using System.ComponentModel.DataAnnotations;
using TruthSocial.Enum;

namespace TruthSocial.DTOs
{
    public class PostViewDto
    {
        public int Id { get; set; }
        public int? GroupId { get; set; }
        public string GroupName { get; set; }
        public string Content { get; set; }
        public List<PostMediaDto> Medias { get; set; }
        public string? ImageUrl
        {
            get
            {
                return Medias?.FirstOrDefault()?.Url;
            }
            set { }
        }
        public string TimeAgo { get; set; }
        public DateTime CreatedAt { get; set; }
        public string AuthorName { get; set; }
        public string AuthorAvatar { get; set; }
        public string AuthorId { get; set; }

        // Thông tin thống kê
        public int TotalReactions { get; set; }
        public ReactionType? MyReaction { get; set; }
        public int? CurrentUserReaction { get; set; }
        public int TotalComments { get; set; }
        public int TotalShares { get; set; }
        public int CommentCount { get; set; }
        public bool IsLikedByMe { get; set; }
        public int? OriginalPostId { get; set; }
        public string? OriginalAuthorName { get; set; }
        public string? OriginalAuthorAvatar { get; set; }
        public string? OriginalContent { get; set; }
        public string? OriginalImageUrl { get; set; }
        public DateTime? OriginalCreatedAt { get; set; }
        public List<PostMediaDto>? OriginalMedias { get; set; }
    }
    public class CreatePostDTO
    {
        [StringLength(2000, ErrorMessage = "Bài viết quá dài")]
        public string Content { get; set; }

        public List<IFormFile>? Files { get; set; }

        public int? GroupId { get; set; }
    }
    public class PostMediaDto
    {
        public string Url { get; set; }
        public string Type { get; set; }
    }
}
