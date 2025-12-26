using AutoMapper;
using Microsoft.EntityFrameworkCore;
using TruthSocial.DTOs;
using TruthSocial.Enum;
using TruthSocial.Interface;
using TruthSocial.Model;

namespace TruthSocial.Service
{
    public class PostService : IPostService
    {
        private readonly TruthSocialDbContext _context;
        private readonly IFileService _fileService;
        private readonly IMapper _mapper;

        public PostService(TruthSocialDbContext context, IFileService fileService, IMapper mapper)
        {
            _context = context;
            _fileService = fileService;
            _mapper = mapper;
        }

        public async Task<int> CreatePostAsync(CreatePostDTO input, string userId, int? groupId = null)
        {
            var post = new Post
            {
                UserId = userId,
                Content = input.Content,
                GroupId = groupId,
                CreatedAt = DateTime.UtcNow,
                Medias = new List<PostMedia>()
            };

            // Xử lý danh sách file
            if (input.Files != null && input.Files.Count > 0)
            {
                foreach (var file in input.Files)
                {
                    string url = await _fileService.UploadImageAsync(file, "posts");
                    var ext = Path.GetExtension(file.FileName).ToLower();
                    var isVideo = new[] { ".mp4", ".mov", ".avi", ".webm" }.Contains(ext);

                    post.Medias.Add(new PostMedia
                    {
                        MediaUrl = url,
                        Type = isVideo ? MediaType.Video : MediaType.Image
                    });
                }
            }

            _context.Posts.Add(post);
            await _context.SaveChangesAsync();

            return post.Id;
        }

        public async Task<List<PostViewDto>> GetNewsFeedAsync(string userId, int pageIndex)
        {
            int pageSize = 10;

            var posts = await _context.Posts
                .Include(p => p.User)
                .Include(p => p.Group)
                .Include(p => p.Reactions)
                .Include(p => p.Comments)
                .Include(p => p.Medias)
                .Include(p => p.OriginalPost).ThenInclude(op => op.User)
                .Include(p => p.OriginalPost).ThenInclude(op => op.Medias)
                .AsSplitQuery()
                .OrderByDescending(p => p.CreatedAt)
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();



            return _mapper.Map<List<PostViewDto>>(posts);
        }

        public async Task<List<PostViewDto>> GetUserPostsAsync(string userId)
        {
            var posts = await _context.Posts
                .Include(p => p.User)
                .Include(p => p.Reactions)
                .Include(p => p.Comments)
                .Include(p => p.Medias)
                .Include(p => p.OriginalPost).ThenInclude(op => op.User)
                .Include(p => p.OriginalPost).ThenInclude(op => op.Medias)
                .AsSplitQuery()
                .Where(p => p.UserId == userId)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();

            return _mapper.Map<List<PostViewDto>>(posts);
        }

        public async Task SharePostAsync(string userId, int postId)
        {
            var originalPost = await _context.Posts.FindAsync(postId);
            if (originalPost == null) return;

            int realOriginalId = originalPost.OriginalPostId ?? postId;

            var newPost = new Post
            {
                UserId = userId,
                Content = "Đã chia sẻ một bài viết.",
                OriginalPostId = realOriginalId,
                CreatedAt = DateTime.UtcNow,
                ShareCount = 0,
                Medias = new List<PostMedia>() // Khởi tạo list rỗng
            };

            _context.Posts.Add(newPost);

            var rootPost = await _context.Posts.FindAsync(realOriginalId);
            if (rootPost != null) rootPost.ShareCount++;

            await _context.SaveChangesAsync();
        }

        // Cập nhật hàm này để tương thích với model mới
        public async Task CreateSystemPostAsync(string userId, string content, string imageUrl)
        {
            var post = new Post
            {
                UserId = userId,
                Content = content,
                CreatedAt = DateTime.UtcNow,
                Medias = new List<PostMedia>()
            };

            if (!string.IsNullOrEmpty(imageUrl))
            {
                post.Medias.Add(new PostMedia
                {
                    MediaUrl = imageUrl,
                    Type = MediaType.Image // Mặc định là ảnh
                });
            }

            _context.Posts.Add(post);
            await _context.SaveChangesAsync();
        }
    }
}

