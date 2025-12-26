namespace TruthSocial.Interface
{
    public interface IFileService
    {
        // Nhận vào file, trả về đường dẫn URL ảnh (string)
        Task<string> UploadImageAsync(IFormFile file, string folderName);

        // Xóa ảnh (khi xóa bài viết)
        Task DeleteImageAsync(string fileUrl);
    }
}
