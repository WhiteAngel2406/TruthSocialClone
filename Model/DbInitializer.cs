using Microsoft.AspNetCore.Identity;
using TruthSocial.Enum;
namespace TruthSocial.Model
{
    public static class DbInitializer
    {
        public static async Task Initialize(IServiceProvider serviceProvider)
        {
            var context = serviceProvider.GetRequiredService<TruthSocialDbContext>();
            var userManager = serviceProvider.GetRequiredService<UserManager<User>>();

            context.Database.EnsureCreated();

            // 1. KIỂM TRA: Nếu đã có User thì return luôn
            if (context.Users.Any()) return;

            // 2. TẠO LIST USER
            var users = new List<User>
            {
                new User { UserName = "admin@truth.com", Email = "admin@truth.com", FullName = "Admin Quản Trị", AvatarUrl = "https://ui-avatars.com/api/?name=Admin&background=random", EmailConfirmed = true },
                new User { UserName = "nam@truth.com", Email = "nam@truth.com", FullName = "Nguyễn Văn Nam", AvatarUrl = "https://ui-avatars.com/api/?name=Nam&background=random", Bio = "Thích code dạo", EmailConfirmed = true },
                new User { UserName = "lan@truth.com", Email = "lan@truth.com", FullName = "Trần Thị Lan", AvatarUrl = "https://ui-avatars.com/api/?name=Lan&background=random", Bio = "Yêu màu hồng", EmailConfirmed = true },
                new User { UserName = "elon@truth.com", Email = "elon@truth.com", FullName = "Elon Musk Fake", AvatarUrl = "https://ui-avatars.com/api/?name=Elon&background=random", Bio = "To the Moon 🚀", EmailConfirmed = true }
            };

            foreach (var user in users)
            {
                var result = await userManager.CreateAsync(user, "Admin@123"); // Pass mạnh để đảm bảo thành công
                if (!result.Succeeded)
                {
                    // Log lỗi ra console để debug nếu cần
                    foreach (var err in result.Errors) Console.WriteLine($"Lỗi tạo {user.UserName}: {err.Description}");
                }
            }

            // --- QUAN TRỌNG: LẤY LẠI USER TỪ DB ĐỂ ĐẢM BẢO KHÔNG NULL ---
            var admin = await userManager.FindByEmailAsync("admin@truth.com");
            var nam = await userManager.FindByEmailAsync("nam@truth.com");
            var lan = await userManager.FindByEmailAsync("lan@truth.com");
            var elon = await userManager.FindByEmailAsync("elon@truth.com");

            // Kiểm tra null trước khi dùng (Tránh crash ứng dụng)
            if (admin == null || nam == null || lan == null || elon == null)
            {
                Console.WriteLine("Lỗi: Không tìm thấy User vừa tạo. Dừng seeding.");
                return;
            }

            // 3. TẠO GROUPS
            var groups = new List<Group>
            {
                new Group { Name = "Hội Yêu Mèo", Description = "Nơi chia sẻ ảnh hoàng thượng", CreatorId = lan.Id, IsPrivate = false, CreatedAt = DateTime.UtcNow },
                new Group { Name = "Cộng Đồng .NET", Description = "Chia sẻ kiến thức C#", CreatorId = nam.Id, IsPrivate = false, CreatedAt = DateTime.UtcNow }
            };
            context.Groups.AddRange(groups);
            await context.SaveChangesAsync(); // Lưu Group trước để lấy ID

            // 4. TẠO POSTS (Có sửa để tương thích với PostMedia mới nếu có)
            var posts = new List<Post>
            {
                new Post { Content = "Chào mọi người, mình là thành viên mới!", UserId = nam.Id, CreatedAt = DateTime.UtcNow.AddHours(-5) },
                new Post { Content = "Hôm nay trời đẹp quá.", UserId = lan.Id, CreatedAt = DateTime.UtcNow.AddHours(-2) },
                new Post { Content = "Mars is waiting... 🚀", UserId = elon.Id, CreatedAt = DateTime.UtcNow.AddMinutes(-30) },
                new Post { Content = "Mèo nhà mình mới đẻ nè", UserId = lan.Id, GroupId = groups[0].Id, CreatedAt = DateTime.UtcNow.AddHours(-1) }
            };

            // Nếu bạn đã thêm List<PostMedia> vào Post thì khởi tạo nó luôn để tránh null
            foreach (var p in posts) p.Medias = new List<PostMedia>();

            context.Posts.AddRange(posts);
            await context.SaveChangesAsync();

            // 5. TẠO REACTIONS
            var reactions = new List<Reaction>
            {
                new Reaction { UserId = nam.Id, PostId = posts[1].Id, Type = ReactionType.Like, CreatedAt = DateTime.UtcNow },
                new Reaction { UserId = lan.Id, PostId = posts[0].Id, Type = ReactionType.Love, CreatedAt = DateTime.UtcNow }
            };
            context.Reactions.AddRange(reactions);

            // 6. TẠO COMMENTS
            var comments = new List<Comment>
            {
                new Comment { Content = "Chào mừng bạn nha!", UserId = lan.Id, PostId = posts[0].Id, CreatedAt = DateTime.UtcNow.AddHours(-4) },
                new Comment { Content = "Cho xin 1 vé đi sao Hỏa với", UserId = nam.Id, PostId = posts[2].Id, CreatedAt = DateTime.UtcNow.AddMinutes(-20) }
            };
            context.Comments.AddRange(comments);

            await context.SaveChangesAsync();
        }
    }
}
