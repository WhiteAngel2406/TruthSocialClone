using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TruthSocial.DTOs;
using TruthSocial.Interface;
using TruthSocial.Model;

namespace TruthSocial.Pages.Profile
{
    public class EditModel : PageModel
    {
        private readonly UserManager<User> _userManager;
        private readonly IFileService _fileService;
        private readonly IPostService _postService;
        public EditModel(UserManager<User> userManager, IFileService fileService, IPostService postService)
        {
            _userManager = userManager;
            _fileService = fileService;
            _postService = postService;
        }

        [BindProperty]
        public ProfileEditDto Input { get; set; }

        // Biến này để hiển thị ảnh cũ ra màn hình
        public string CurrentAvatarUrl { get; set; }
        public string CurrentCoverUrl { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToPage("/Account/Login", new { area = "Identity" });

            // Đổ dữ liệu hiện tại vào Form
            Input = new ProfileEditDto
            {
                FullName = user.FullName,
                Bio = user.Bio,
                Location = user.Location,
                JobTitle = user.JobTitle,
                Company = user.Company,
                WebsiteUrl = user.WebsiteUrl,
                DateOfBirth = user.DateOfBirth
            };

            CurrentAvatarUrl = user.AvatarUrl;
            CurrentCoverUrl = user.CoverImageUrl;

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound();

            if (!ModelState.IsValid) return Page();

            // Cập nhật thông tin cơ bản
            user.FullName = Input.FullName;
            user.Bio = Input.Bio;
            user.Location = Input.Location;
            user.JobTitle = Input.JobTitle;
            user.Company = Input.Company;
            user.WebsiteUrl = Input.WebsiteUrl;
            user.DateOfBirth = Input.DateOfBirth;

            // --- 3. LOGIC XỬ LÝ AVATAR MỚI ---
            if (Input.AvatarUpload != null)
            {
                // Upload ảnh
                string avatarUrl = await _fileService.UploadImageAsync(Input.AvatarUpload, "avatars");
                user.AvatarUrl = avatarUrl; // Cập nhật cho User

                // TỰ ĐỘNG ĐĂNG BÀI
                await _postService.CreateSystemPostAsync(
                    user.Id,
                    $"{user.FullName} đã cập nhật ảnh đại diện.",
                    avatarUrl // Dùng lại chính link ảnh vừa upload
                );
            }

            // --- 4. LOGIC XỬ LÝ ẢNH BÌA MỚI ---
            if (Input.CoverUpload != null)
            {
                // Upload ảnh
                string coverUrl = await _fileService.UploadImageAsync(Input.CoverUpload, "covers");
                user.CoverImageUrl = coverUrl; // Cập nhật cho User

                // TỰ ĐỘNG ĐĂNG BÀI
                await _postService.CreateSystemPostAsync(
                    user.Id,
                    $"{user.FullName} đã cập nhật ảnh bìa mới.",
                    coverUrl
                );
            }

            await _userManager.UpdateAsync(user);

            TempData["Success"] = "Cập nhật hồ sơ thành công!";
            return RedirectToPage("./Profile", new { id = user.Id });
        }
    }
}