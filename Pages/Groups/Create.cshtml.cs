using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using TruthSocial.Enum;
using TruthSocial.Interface;
using TruthSocial.Model;

namespace TruthSocial.Pages.Groups
{

    [Authorize] // Bắt buộc đăng nhập mới được tạo nhóm
    public class CreateModel : PageModel
    {
        private readonly TruthSocialDbContext _context;
        private readonly UserManager<User> _userManager;
        private readonly IFileService _fileService;

        public CreateModel(TruthSocialDbContext context, UserManager<User> userManager, IFileService fileService)
        {
            _context = context;
            _userManager = userManager;
            _fileService = fileService;
        }

        [BindProperty]
        public InputModel Input { get; set; }

        public class InputModel
        {
            [Required(ErrorMessage = "Vui lòng nhập tên nhóm")]
            [StringLength(100, ErrorMessage = "Tên nhóm tối đa 100 ký tự")]
            public string Name { get; set; }

            public string Description { get; set; }

            public bool IsPrivate { get; set; } = false; // Mặc định là công khai

            public IFormFile? CoverImage { get; set; }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToPage("/Account/Login", new { area = "Identity" });

            // 1. Upload ảnh bìa (Nếu có)
            string coverUrl = null;
            if (Input.CoverImage != null)
            {
                // Upload vào thư mục "groups"
                coverUrl = await _fileService.UploadImageAsync(Input.CoverImage, "groups");
            }

            // 2. Tạo Group
            var group = new Group
            {
                Name = Input.Name,
                Description = Input.Description,
                IsPrivate = Input.IsPrivate,
                CoverImageUrl = coverUrl,
                CreatorId = user.Id,
                CreatedAt = DateTime.UtcNow
            };

            _context.Groups.Add(group);
            await _context.SaveChangesAsync();

            var member = new GroupMember
            {
                GroupId = group.Id,
                UserId = user.Id,
                Role = GroupRole.Admin, // Hoặc enum tương ứng
                JoinedAt = DateTime.UtcNow
            };
            _context.GroupMembers.Add(member);
            await _context.SaveChangesAsync();


            // 4. Chuyển hướng về trang chi tiết nhóm vừa tạo
            return RedirectToPage("./Detail", new { id = group.Id });
        }
    }
}

