using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using TruthSocial.DTOs;
using TruthSocial.Enum;
using TruthSocial.Hubs;
using TruthSocial.Interface;
using TruthSocial.Model;

namespace TruthSocial.Pages.Groups
{
    public class DetailModel : PageModel
    {
        private readonly TruthSocialDbContext _context;
        private readonly IMapper _mapper;
        private readonly IPostService _postService;
        private readonly ICommentService _commentService;
        private readonly IHubContext<PostHub> _hubContext;

        private readonly UserManager<User> _userManager;
        public int MemberCount { get; set; }
        public DetailModel(TruthSocialDbContext context, IMapper mapper, IPostService postService, UserManager<User> userManager, ICommentService commentService, IHubContext<PostHub> hubContext)
        {
            _context = context;
            _mapper = mapper;
            _postService = postService;
            _userManager = userManager;
            _commentService = commentService;
            _hubContext = hubContext;
        }
        [BindProperty(SupportsGet = true)] //Cho phép nhận dữ liệu từ URL
        public string SearchQuery { get; set; }
        public Group Group { get; set; }
        public List<PostViewDto> Posts { get; set; } // Danh sách bài viết trong nhóm
        [BindProperty]
        public CreatePostDTO PostInput { get; set; }
        public bool IsMember { get; set; }
        public async Task<IActionResult> OnGetAsync(int id)
        {
            if (Group == null)
            {
                return NotFound(); // Không tìm thấy nhóm
            }
            var currentUserId = _userManager.GetUserId(User);
            if (currentUserId != null)
            {
                IsMember = await _context.GroupMembers
                    .AnyAsync(gm => gm.GroupId == id && gm.UserId == currentUserId);
            }
            // 1. Lấy thông tin nhóm
            Group = await _context.Groups
                .Include(g => g.Creator)
                .FirstOrDefaultAsync(m => m.Id == id);
            MemberCount = await _context.GroupMembers.CountAsync(gm => gm.GroupId == id);
            var postsQuery = _context.Posts
             .Include(p => p.User)
             .Include(p => p.Medias)
             .Include(p => p.Reactions)
             .Include(p => p.Comments)
             .Where(p => p.GroupId == id);
            if (!string.IsNullOrEmpty(SearchQuery))
            {
                postsQuery = postsQuery.Where(p =>
                    p.Content.Contains(SearchQuery) ||
                    p.User.FullName.Contains(SearchQuery));
            }
            var postsList = await postsQuery
        .OrderByDescending(p => p.CreatedAt)
        .ToListAsync();
            Posts = _mapper.Map<List<PostViewDto>>(postsList);
            return Page();
        }
        public async Task<IActionResult> OnPostAsync(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToPage("/Account/Login", new { area = "Identity" });
            if (!string.IsNullOrWhiteSpace(PostInput.Content) || (PostInput.Files != null && PostInput.Files.Count > 0))
            {
                // Gọi Service tạo bài, truyền ID nhóm vào
                await _postService.CreatePostAsync(PostInput, user.Id, groupId: id);
            }

            // Refresh lại trang để thấy bài mới
            return RedirectToPage(new { id = id });
        }
        public async Task<IActionResult> OnPostTogglePrivacyAsync(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToPage("/Account/Login", new { area = "Identity" });

            // 1. Lấy thông tin nhóm
            var group = await _context.Groups.FindAsync(id);
            if (group == null) return NotFound();

            // 2. Kiểm tra quyền: Chỉ Admin (người tạo) mới được đổi
            // Nếu bạn đã có bảng GroupMember với Role Admin thì check kỹ hơn ở đây
            if (group.CreatorId != user.Id)
            {
                return Forbid(); // Không có quyền
            }

            // 3. Đổi trạng thái (Đảo ngược true/false)
            group.IsPrivate = !group.IsPrivate;

            // 4. Lưu vào Database
            await _context.SaveChangesAsync();

            // 5. Load lại trang để cập nhật giao diện
            return RedirectToPage(new { id = id });
        }
        public async Task<IActionResult> OnPostReactAsync(int postId, int type)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return new JsonResult(new { success = false, message = "Chưa đăng nhập" });

            var existingReact = await _context.Reactions
                .FirstOrDefaultAsync(r => r.UserId == user.Id && r.PostId == postId);

            string action = "";
            int reactionType = type;

            if (existingReact != null)
            {
                if ((int)existingReact.Type == type) // Bấm lại nút cũ -> Bỏ like
                {
                    _context.Reactions.Remove(existingReact);
                    action = "removed";
                }
                else // Đổi kiểu like (VD: từ Like sang Haha)
                {
                    existingReact.Type = (ReactionType)type;
                    existingReact.CreatedAt = DateTime.UtcNow;
                    action = "updated";
                }
            }
            else // Chưa like -> Tạo mới
            {
                var react = new Reaction
                {
                    UserId = user.Id,
                    PostId = postId,
                    Type = (ReactionType)type,
                    CreatedAt = DateTime.UtcNow
                };
                _context.Reactions.Add(react);
                action = "added";
            }

            await _context.SaveChangesAsync();

            // Đếm lại số lượng để cập nhật giao diện
            var newCount = await _context.Reactions.CountAsync(r => r.PostId == postId);

            // Gửi thông báo Realtime (SignalR)
            await _hubContext.Clients.All.SendAsync("ReceiveReaction", postId, newCount);

            return new JsonResult(new { success = true, newCount, action, reactionType });
        }
        public async Task<IActionResult> OnPostToggleJoinAsync(int groupId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return new JsonResult(new { success = false, message = "Chưa đăng nhập" });

            // Kiểm tra đã tham gia chưa
            var membership = await _context.GroupMembers
                .FirstOrDefaultAsync(gm => gm.GroupId == groupId && gm.UserId == user.Id);

            string status = ""; // "joined" hoặc "left"

            if (membership != null)
            {
                // Đã tham gia -> Rời nhóm
                // (Optional: Kiểm tra nếu là Creator thì không cho rời hoặc cảnh báo)
                _context.GroupMembers.Remove(membership);
                status = "left";
            }
            else
            {
                // Chưa tham gia -> Thêm vào
                var newMember = new GroupMember
                {
                    GroupId = groupId,
                    UserId = user.Id,
                    Role = GroupRole.Member, // Enum Role của bạn
                    JoinedAt = DateTime.UtcNow
                };
                _context.GroupMembers.Add(newMember);
                status = "joined";
            }

            await _context.SaveChangesAsync();

            // Đếm lại số thành viên
            var memberCount = await _context.GroupMembers.CountAsync(gm => gm.GroupId == groupId);

            return new JsonResult(new { success = true, status, memberCount });
        }
        public async Task<IActionResult> OnGetLoadCommentsAsync(int postId)
        {
            var comments = await _context.Comments
                .Include(c => c.User)
                .Where(c => c.PostId == postId)
                .OrderBy(c => c.CreatedAt) // Cũ nhất lên trước
                .Select(c => new
                {
                    c.Id,
                    c.Content,
                    c.CreatedAt,
                    c.UserId,
                    UserName = c.User.FullName,
                    UserAvatar = c.User.AvatarUrl,
                    c.ParentCommentId
                })
                .ToListAsync();

            return new JsonResult(new { success = true, data = comments });
        }
        public async Task<IActionResult> OnPostAddCommentAsync(int postId, string content, int? parentCommentId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return new JsonResult(new { success = false, message = "Chưa đăng nhập" });

            if (string.IsNullOrWhiteSpace(content))
                return new JsonResult(new { success = false, message = "Nội dung trống" });

            var comment = new Comment
            {
                PostId = postId,
                UserId = user.Id,
                Content = content,
                ParentCommentId = parentCommentId,
                CreatedAt = DateTime.UtcNow
            };

            _context.Comments.Add(comment);
            await _context.SaveChangesAsync();

            var post = await _context.Posts.FindAsync(postId);

            // Chỉ tạo thông báo nếu người comment KHÔNG PHẢI là chủ bài viết
            if (post != null && post.UserId != user.Id)
            {
                var notif = new Notification
                {
                    ReceiverId = post.UserId, // Gửi cho chủ bài viết
                    SenderId = user.Id,       // Người gửi là người đang login
                    Content = $"{user.FullName} đã bình luận bài viết của bạn.",
                    Url = $"/Groups/Detail/{post.GroupId}?postId={post.Id}", // Link bấm vào
                    IsRead = false,
                    CreatedAt = DateTime.UtcNow
                };

                _context.Notifications.Add(notif);
                await _context.SaveChangesAsync(); // Lưu thông báo

                // 3. Gửi SignalR riêng cho chủ bài viết
                await _hubContext.Clients.User(post.UserId).SendAsync("ReceiveNotification", notif.Content);
            }

            // Chuẩn bị dữ liệu trả về để vẽ lên giao diện ngay
            var commentDto = new
            {
                comment.Id,
                comment.Content,
                comment.CreatedAt,
                comment.UserId,
                UserName = user.FullName,
                UserAvatar = user.AvatarUrl,
                comment.ParentCommentId
            };

            // Gửi Realtime
            await _hubContext.Clients.All.SendAsync("ReceiveComment", postId, commentDto);

            return new JsonResult(new { success = true, data = commentDto });
        }

        public async Task<IActionResult> OnPostShareToProfileAsync(int postId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return new JsonResult(new { success = false, message = "Chưa đăng nhập" });

            // 1. Tìm bài viết gốc VÀ lấy luôn thông tin Nhóm
            var originalPost = await _context.Posts
                .Include(p => p.Group) //  thông tin nhóm để lấy tên
                .FirstOrDefaultAsync(p => p.Id == postId);

            if (originalPost == null) return new JsonResult(new { success = false, message = "Bài viết không tồn tại" });

            // Lấy tên nhóm (Kiểm tra null cho chắc chắn)
            string groupName = originalPost.Group?.Name ?? "nhóm";

            // 2. Tạo bài viết chia sẻ mới
            var sharedPost = new Post
            {
                UserId = user.Id,
                Content = $"Đã chia sẻ một bài viết từ nhóm {groupName}",
                CreatedAt = DateTime.UtcNow,
                GroupId = null, // Về tường nhà
                OriginalPostId = postId,
                ShareCount = 0,
                TotalReactions = 0,
                TotalComments = 0
            };

            _context.Posts.Add(sharedPost);

            // 3. Tăng số lượt share của bài gốc
            originalPost.ShareCount++;

            await _context.SaveChangesAsync();

            return new JsonResult(new { success = true, newCount = originalPost.ShareCount });
        }
    }

}
