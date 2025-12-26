using TruthSocial.DTOs;

namespace TruthSocial.Interface
{
    public interface ICommentService
    {
        // Thêm bình luận mới, trả về DTO để hiển thị ngay
        Task<CommentViewDto> AddCommentAsync(int postId, string userId, string content, IFormFile? image = null, int? parentId = null);

        // Lấy danh sách bình luận của 1 bài (để làm tính năng "Xem thêm bình luận" sau này)
        Task<List<CommentViewDto>> GetCommentsByPostIdAsync(int postId);

    }
}
