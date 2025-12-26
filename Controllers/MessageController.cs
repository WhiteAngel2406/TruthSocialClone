using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TruthSocial.Model;

namespace TruthSocial.Controllers
{
    [Route("api/[controller]")] // Đường dẫn sẽ là: /api/Message
    [ApiController]
    [Authorize] // Bắt buộc đăng nhập mới được gọi API này
    public class MessageController : ControllerBase
    {
        private readonly TruthSocialDbContext _context;
        private readonly UserManager<User> _userManager;

        public MessageController(TruthSocialDbContext context, UserManager<User> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // API: /api/Message/history/USER_ID_CUA_NGUOI_KIA
        [HttpGet("history/{otherUserId}")]
        public async Task<IActionResult> GetChatHistory(string otherUserId)
        {
            // 1. Lấy ID của người đang đăng nhập
            var currentUserId = _userManager.GetUserId(User);

            if (string.IsNullOrEmpty(currentUserId))
                return Unauthorized(); // Chưa đăng nhập thì chặn

            // 2. Truy vấn tin nhắn giữa 2 người
            var messages = await _context.Messages
                .Where(m => (m.SenderId == currentUserId && m.ReceiverId == otherUserId) ||
                            (m.SenderId == otherUserId && m.ReceiverId == currentUserId))
                // Sắp xếp tin nhắn cũ nhất lên đầu (để hiển thị từ trên xuống dưới)
                .OrderBy(m => m.SentAt)
                .Select(m => new
                {
                    Id = m.Id,
                    Content = m.Content,
                    // Cờ này để bên JS biết tin nhắn nào của mình (nằm bên phải), nào của họ (nằm bên trái)
                    IsMe = m.SenderId == currentUserId,
                    Time = m.SentAt.ToLocalTime().ToString("HH:mm dd/MM")
                })
                .ToListAsync();

            // 3. Trả về dữ liệu JSON
            return Ok(messages);
        }
    }
}