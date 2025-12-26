using TruthSocial.DTOs;

namespace TruthSocial.Interface
{
    public interface IPostService
    {
        // Hàm tạo bài viết, trả về ID bài vừa tạo
        Task<int> CreatePostAsync(CreatePostDTO input, string userId, int? groupId = null);
        Task<List<PostViewDto>> GetUserPostsAsync(string userId);

        // Hàm lấy Newsfeed
        Task<List<PostViewDto>> GetNewsFeedAsync(string userId, int pageIndex);
        // Hàm tạo bài viết tự động (khi thay avatar/cover)
        Task CreateSystemPostAsync(string userId, string content, string imageUrl);

    }

}
