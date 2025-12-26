using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TruthSocial.DTOs;
using TruthSocial.Interface;
using TruthSocial.Model;

namespace TruthSocial.Pages.Profile
{
    public class ProfileModel : PageModel
    {
        private readonly UserManager<User> _userManager;
        private readonly IPostService _postService;
        private readonly IMapper _mapper;
        private readonly TruthSocialDbContext _context;
        public ProfileModel(UserManager<User> userManager, IPostService postService, IMapper mapper, TruthSocialDbContext context)
        {
            _userManager = userManager;
            _postService = postService;
            _mapper = mapper;
            _context = context;
        }
        public UserPublicProfileDto UserProfile { get; set; }
        public List<PostViewDto> UserPosts { get; set; }
        public bool IsMe { get; set; } // Biến để check xem đây có phải mình không
        public bool IsFollowing { get; set; }
        public async Task<IActionResult> OnGetAsync(string? id)
        {
            var currentUserId = _userManager.GetUserId(User);
            var targetUserId = string.IsNullOrEmpty(id) ? currentUserId : id;
            if (targetUserId == null)
            {
                return RedirectToPage("/Account/Login", new { area = "Identity" });
            }
            var targetUser = await _userManager.FindByIdAsync(targetUserId);
            if (targetUser == null)
            {
                return NotFound("Không tìm thấy người dùng này.");
            }

            IsMe = (currentUserId == targetUserId);
            // Lấy thông tin User

            // Map sang DTO hiển thị
            UserProfile = _mapper.Map<UserPublicProfileDto>(targetUser);
            UserProfile.FollowersCount = await _context.UserFollows.CountAsync(f => f.TargetId == targetUser.Id);
            UserPosts = await _postService.GetUserPostsAsync(targetUserId);
            if (User.Identity.IsAuthenticated && !IsMe)
            {
                IsFollowing = await _context.UserFollows
                    .AnyAsync(f => f.ObserverId == currentUserId && f.TargetId == targetUser.Id);
            }
            else
            {
                IsFollowing = false;
            }

            // Lấy danh sách bài viết (Của Target User)
            // Lưu ý: Sửa user.Id thành targetUser.Id
            var userPosts = await _context.Posts
                .Include(p => p.User)
                .Include(p => p.Group)
                .Include(p => p.Medias)
                .Include(p => p.Reactions)
                .Include(p => p.Comments)
                .Include(p => p.OriginalPost).ThenInclude(op => op.User)
                .Include(p => p.OriginalPost).ThenInclude(op => op.Medias)
                .Where(p => p.UserId == targetUser.Id) // Lấy bài của targetUser
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();

            // Map bài viết
            UserPosts = _mapper.Map<List<PostViewDto>>(userPosts);

            // Xử lý trạng thái Like/Reaction cho từng bài viết (Theo góc nhìn của người đang xem - CurrentUser)
            if (currentUserId != null)
            {
                foreach (var postDto in UserPosts)
                {
                    var react = await _context.Reactions
                        .FirstOrDefaultAsync(r => r.PostId == postDto.Id && r.UserId == currentUserId);

                    if (react != null)
                    {
                        postDto.MyReaction = react.Type;
                        postDto.CurrentUserReaction = (int)react.Type;
                    }
                }
            }

            return Page();
        }
        public async Task<IActionResult> OnPostToggleFollowAsync(string targetId)
        {
            var currentUserId = _userManager.GetUserId(User);
            if (currentUserId == null) return new JsonResult(new { success = false, message = "Chưa đăng nhập" });

            if (currentUserId == targetId) return new JsonResult(new { success = false, message = "Không thể tự theo dõi chính mình" });

            // 1. Kiểm tra xem đã follow chưa
            var existingFollow = await _context.UserFollows
                .FirstOrDefaultAsync(f => f.ObserverId == currentUserId && f.TargetId == targetId);

            bool isFollowingNow;

            if (existingFollow != null)
            {
                // Đã follow -> Hủy theo dõi (Xóa)
                _context.UserFollows.Remove(existingFollow);
                isFollowingNow = false;
            }
            else
            {
                // Chưa follow -> Thêm mới
                var newFollow = new UserFollow
                {
                    ObserverId = currentUserId,
                    TargetId = targetId,
                    CreatedAt = DateTime.UtcNow
                };
                _context.UserFollows.Add(newFollow);
                isFollowingNow = true;
            }

            await _context.SaveChangesAsync();

            // 2. Đếm lại số người theo dõi để cập nhật giao diện
            var newFollowerCount = await _context.UserFollows.CountAsync(f => f.TargetId == targetId);

            return new JsonResult(new { success = true, isFollowing = isFollowingNow, newCount = newFollowerCount });
        }
        // Code gợi ý để lấy lịch sử chat 1-1
        public JsonResult OnGetLoadMessages(string otherUserId)
        {
            var currentUserId = _userManager.GetUserId(User);

            var messages = _context.Messages
                .Where(m => (m.SenderId == currentUserId && m.ReceiverId == otherUserId) ||
                            (m.SenderId == otherUserId && m.ReceiverId == currentUserId))
                .OrderBy(m => m.SentAt)
                .Select(m => new
                {
                    m.Content,
                    IsMe = m.SenderId == currentUserId,
                    Time = m.SentAt.ToString("HH:mm")
                })
                .ToList();

            return new JsonResult(messages);
        }
    }
}
