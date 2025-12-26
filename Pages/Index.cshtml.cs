using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TruthSocial.DTOs;
using TruthSocial.Enum;
using TruthSocial.Hubs;
using TruthSocial.Interface;
using TruthSocial.Model;

namespace TruthSocial.Pages
{
    [Authorize]
    public class IndexModel : PageModel
    {
        private readonly IPostService _postService;
        private readonly UserManager<User> _userManager;
        private readonly IHubContext<PostHub> _hubContext;
        private readonly ICommentService _commentService;
        private readonly TruthSocialDbContext _context;
        public IndexModel(IPostService postService, UserManager<User> userManager, TruthSocialDbContext context, ICommentService commentService, IHubContext<PostHub> hubContext)
        {
            _postService = postService;
            _userManager = userManager;
            _context = context;
            _commentService = commentService;
            _hubContext = hubContext;
        }

        // Biến chứa danh sách bài viết để hiển thị ra View
        public List<PostViewDto> Posts { get; set; } = new List<PostViewDto>();
        public string CurrentUserFullName { get; set; }
        public string CurrentUserAvatar { get; set; }
        [BindProperty]
        public CreatePostDTO PostInput { get; set; }

        public string CurrentUserId { get; set; }
        public async Task OnGetAsync()
        {
            CurrentUserId = _userManager.GetUserId(User);
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            //  Lấy thông tin User hiện tại
            if (userId != null)
            {
                var user = await _userManager.FindByIdAsync(userId);
                if (user != null)
                {
                    CurrentUserFullName = user.FullName ?? user.UserName; // Nếu chưa có tên thì lấy tạm username
                    CurrentUserAvatar = user.AvatarUrl;
                }
            }

            Posts = await _postService.GetNewsFeedAsync(userId, 1);
        }
        // Hàm xử lý khi bấm nút "Đăng"
        public async Task<IActionResult> OnPostAsync()
        {
            if (!User.Identity.IsAuthenticated)
            {
                return RedirectToPage("/Account/Login", new { area = "Identity" });
            }
            //  Phải có (Nội dung) HOẶC (File đính kèm)
            bool hasContent = !string.IsNullOrWhiteSpace(PostInput.Content);
            bool hasFiles = PostInput.Files != null && PostInput.Files.Count > 0;

            if (!hasContent && !hasFiles)
            {
                ModelState.AddModelError(string.Empty, "Bạn hãy viết gì đó hoặc chọn ảnh/video để đăng bài nhé!");
            }
            if (!ModelState.IsValid)
            {
                // Load lại dữ liệu để hiển thị lại trang (giữ nguyên logic cũ của bạn)
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                Posts = await _postService.GetNewsFeedAsync(userId, 1);

                // Quan trọng: Phải lấy lại thông tin user để hiển thị avatar ở form đăng bài
                var user = await _userManager.FindByIdAsync(userId);
                if (user != null)
                {
                    CurrentUserFullName = user.FullName ?? user.UserName;
                    CurrentUserAvatar = user.AvatarUrl;
                }

                return Page();
            }

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            await _postService.CreatePostAsync(PostInput, currentUserId);
            await _hubContext.Clients.All.SendAsync("ReceiveNewPostNotification", currentUserId);
            TempData["Success"] = "Đăng bài thành công!";
            return RedirectToPage();
        }
        public async Task<IActionResult> OnPostDeletePostAsync(int postId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return new JsonResult(new { success = false, message = "Chưa đăng nhập" });

            var post = await _context.Posts.FindAsync(postId);
            if (post == null) return new JsonResult(new { success = false, message = "Bài viết không tồn tại" });

            // Bảo mật: Chỉ chính chủ mới được xóa
            if (post.UserId != user.Id) return new JsonResult(new { success = false, message = "Bạn không có quyền xóa bài này" });

            _context.Posts.Remove(post);
            await _context.SaveChangesAsync();

            return new JsonResult(new { success = true });
        }
        public async Task<IActionResult> OnPostReactAsync(int postId, int type)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return new JsonResult(new { success = false, message = "Chưa đăng nhập" });

            // Tìm xem user đã thả cái gì vào bài này chưa
            var existingReaction = await _context.Reactions
                .FirstOrDefaultAsync(r => r.PostId == postId && r.UserId == userId);

            string action = "";

            if (existingReaction != null)
            {
                // Nếu bấm lại icon y hệt -> Bỏ like (Unlike)
                if ((int)existingReaction.Type == type)
                {
                    _context.Reactions.Remove(existingReaction);
                    action = "removed";
                }
                else
                {
                    // Nếu bấm icon khác -> Đổi cảm xúc (Ví dụ từ Like sang Love)
                    existingReaction.Type = (ReactionType)type;
                    action = "updated";
                }
            }
            else
            {
                // Chưa thả gì -> Tạo mới
                var newReaction = new Reaction
                {
                    PostId = postId,
                    UserId = userId,
                    Type = (ReactionType)type,
                    CreatedAt = DateTime.UtcNow
                };
                _context.Reactions.Add(newReaction);
                action = "added";
            }

            await _context.SaveChangesAsync();

            // Đếm lại tổng số reaction để cập nhật giao diện
            var newCount = await _context.Reactions.CountAsync(r => r.PostId == postId);
            await _hubContext.Clients.All.SendAsync("ReceiveReaction", postId, newCount);
            return new JsonResult(new
            {
                success = true,
                action = action,
                newCount = newCount,
                reactionType = type
            });
        }
        public async Task<IActionResult> OnPostEditPostAsync(int postId, string newContent)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return new JsonResult(new { success = false, message = "Chưa đăng nhập" });

            var post = await _context.Posts.FindAsync(postId);
            if (post == null) return new JsonResult(new { success = false, message = "Bài viết không tồn tại" });

            if (post.UserId != user.Id) return new JsonResult(new { success = false, message = "Không có quyền sửa" });

            post.Content = newContent;
            // post.UpdatedAt = DateTime.UtcNow; // Nếu bạn có cột này thì cập nhật

            await _context.SaveChangesAsync();

            return new JsonResult(new { success = true, newContent = post.Content });
        }
        public async Task<IActionResult> OnPostAddCommentAsync(int postId, string content, IFormFile? image)
        {
            var userId = _userManager.GetUserId(User);
            if (userId == null) return new JsonResult(new { success = false, message = "Chưa đăng nhập" });

            if (string.IsNullOrWhiteSpace(content) && image == null)
                return new JsonResult(new { success = false, message = "Nội dung trống" });

            try
            {
                // Gọi Service tạo comment
                var newComment = await _commentService.AddCommentAsync(postId, userId, content);
                await _hubContext.Clients.All.SendAsync("ReceiveComment", postId, newComment);
                // Trả về JSON thành công kèm dữ liệu comment mới
                return new JsonResult(new { success = true, data = newComment });
            }
            catch (Exception ex)
            {

                return new JsonResult(new { success = false, message = ex.Message });
            }
        }
        public async Task<IActionResult> OnPostShareAsync(int postId)
        {
            var post = await _context.Posts.FindAsync(postId);
            if (post == null) return new JsonResult(new { success = false });

            post.ShareCount++; // Tăng số lượng
            await _context.SaveChangesAsync();

            return new JsonResult(new { success = true, newCount = post.ShareCount });
        }
        public async Task<IActionResult> OnGetLoadCommentsAsync(int postId)
        {
            var comments = await _commentService.GetCommentsByPostIdAsync(postId);
            return new JsonResult(new { success = true, data = comments });
        }
    }

}

