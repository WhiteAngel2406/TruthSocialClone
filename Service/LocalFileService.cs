using TruthSocial.Interface;

namespace TruthSocial.Service
{
    public class LocalFileService : IFileService
    {
        private readonly IWebHostEnvironment _environment;

        public LocalFileService(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        public async Task<string> UploadImageAsync(IFormFile file, string folderName)
        {
            if (file == null || file.Length == 0) return null;

            // 1. Tạo tên file độc nhất (tránh trùng tên)
            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);

            // 2. Xác định đường dẫn lưu: wwwroot/uploads/posts
            var uploadPath = Path.Combine(_environment.WebRootPath, "uploads", folderName);

            if (!Directory.Exists(uploadPath))
                Directory.CreateDirectory(uploadPath);

            var filePath = Path.Combine(uploadPath, fileName);

            // 3. Lưu file
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            // 4. Trả về đường dẫn URL để lưu vào DB
            return $"/uploads/{folderName}/{fileName}";
        }

        public Task DeleteImageAsync(string fileUrl)
        {
            // Logic xóa file local (bạn có thể tự bổ sung sau)
            return Task.CompletedTask;
        }
    }
}
