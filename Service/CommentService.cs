using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TruthSocial.DTOs;
using TruthSocial.Interface;
using TruthSocial.Model;

namespace TruthSocial.Service
{
    public class CommentService : ICommentService
    {
        private readonly TruthSocialDbContext _context;
        private readonly IMapper _mapper;
        private readonly IFileService _fileService;
        private readonly IHttpContextAccessor _httpContextAccessor; // 1. Khai báo thêm

        // 2. Inject IHttpContextAccessor vào Constructor
        public CommentService(TruthSocialDbContext context, IMapper mapper, IFileService fileService, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _mapper = mapper;
            _fileService = fileService;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<CommentViewDto> AddCommentAsync(int postId, string userId, string content, IFormFile? image, int? parentId = null)
        {
            string imageUrl = null;

            if (image != null)
            {
                imageUrl = await _fileService.UploadImageAsync(image, "comments");
            }

            var comment = new Comment
            {
                PostId = postId,
                UserId = userId,
                Content = content,
                ImageUrl = imageUrl,
                ParentCommentId = parentId, // Lưu ID cha nếu có
                CreatedAt = DateTime.UtcNow
            };

            _context.Comments.Add(comment);
            await _context.SaveChangesAsync();

            // Load lại User để lấy Avatar, Tên map sang DTO
            await _context.Entry(comment).Reference(c => c.User).LoadAsync();

            return _mapper.Map<CommentViewDto>(comment);
        }

        public async Task<List<CommentViewDto>> GetCommentsByPostIdAsync(int postId)
        {
            // 4. Lấy CurrentUserId đúng cách từ HttpContext
            var currentUserId = _httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);
            var comments = await _context.Comments
                .Include(c => c.User)
                .Include(c => c.Reactions)
                .Where(c => c.PostId == postId)
                .OrderBy(c => c.CreatedAt)
                .Select(c => new CommentViewDto
                {
                    Id = c.Id,
                    ParentId = c.ParentCommentId,
                    Content = c.Content,
                    ImageUrl = c.ImageUrl,
                    CreatedAt = c.CreatedAt,
                    UserId = c.UserId,
                    UserName = c.User.FullName ?? c.User.UserName,
                    UserAvatar = c.User.AvatarUrl,
                    LikeCount = c.Reactions.Count,
                    // Kiểm tra xem User hiện tại có trong list Reaction không
                    IsLikedByMe = currentUserId != null && c.Reactions.Any(r => r.UserId == currentUserId)
                })
                .ToListAsync();

            return comments;
        }
    }
}
