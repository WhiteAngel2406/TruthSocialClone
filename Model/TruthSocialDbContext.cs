using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace TruthSocial.Model
{
    public class TruthSocialDbContext : IdentityDbContext<User> // Lưu ý: Dùng ApplicationUser nếu bạn đã tạo class này
    {
        public TruthSocialDbContext(DbContextOptions<TruthSocialDbContext> options) : base(options) { }

        public DbSet<Post> Posts { get; set; }
        public DbSet<Comment> Comments { get; set; }
        public DbSet<Reaction> Reactions { get; set; }
        public DbSet<Group> Groups { get; set; }
        public DbSet<GroupMember> GroupMembers { get; set; }
        public DbSet<Message> Messages { get; set; }
        public DbSet<UserFollow> UserFollows { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<CommentReaction> CommentReactions { get; set; }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Đổi tên các bảng Identity mặc định
            builder.Entity<User>().ToTable("TruthUsers"); // Sửa User thành ApplicationUser nếu cần
            builder.Entity<Post>().ToTable("TruthPosts");
            builder.Entity<Reaction>().ToTable("TruthReactions");
            builder.Entity<Comment>().ToTable("TruthComments");
            builder.Entity<UserFollow>().ToTable("TruthFollows");
            builder.Entity<Notification>().ToTable("TruthNotifications");
            builder.Entity<CommentReaction>().ToTable("TruthCommentReactions");
            // Khóa chính phức hợp (1 người chỉ thả 1 reaction cho 1 bài)
            builder.Entity<Reaction>()
                .HasKey(k => new { k.PostId, k.UserId });

            // Quan hệ với Post (Xóa bài -> Xóa Reaction)
            builder.Entity<Reaction>()
                .HasOne(r => r.Post)
                .WithMany(p => p.Reactions)
                .HasForeignKey(r => r.PostId)
                .OnDelete(DeleteBehavior.Cascade);

            // Quan hệ với User 
            builder.Entity<Reaction>()
                .HasOne(r => r.User)
                .WithMany()
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Restrict);
            // --- CẤU HÌNH BẢNG USER FOLLOW ---
            builder.Entity<UserFollow>(entity =>
            {
                entity.HasKey(e => new { e.ObserverId, e.TargetId });

                entity.HasOne(e => e.Observer)
                    .WithMany()
                    .HasForeignKey(e => e.ObserverId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Target)
                    .WithMany()
                    .HasForeignKey(e => e.TargetId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // --- CẤU HÌNH GROUP & MEMBER ---
            builder.Entity<GroupMember>()
        .HasIndex(gm => new { gm.GroupId, gm.UserId }).IsUnique();
            builder.Entity<Group>().ToTable("TruthGroups");
            builder.Entity<GroupMember>().ToTable("TruthGroupMembers");

            builder.Entity<GroupMember>()
                .HasKey(gm => gm.Id);

            builder.Entity<GroupMember>()
                .HasOne(gm => gm.Group)
                .WithMany(g => g.Members)
                .HasForeignKey(gm => gm.GroupId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<GroupMember>()
                .HasOne(gm => gm.User)
                .WithMany()
                .HasForeignKey(gm => gm.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // --- CẤU HÌNH QUAN HỆ GROUP - CREATOR ---
            builder.Entity<Group>()
                .HasOne(g => g.Creator)
                .WithMany()
                .HasForeignKey(g => g.CreatorId)
                .OnDelete(DeleteBehavior.Restrict);

            // --- CẤU HÌNH POST - GROUP ---
            builder.Entity<Post>()
                .HasOne(p => p.Group)
                .WithMany(g => g.Posts)
                .HasForeignKey(p => p.GroupId)
                .OnDelete(DeleteBehavior.Cascade);


            //  Xóa User sẽ KHÔNG tự động xóa Post bằng lệnh SQL.
            builder.Entity<Post>()
                .HasOne(p => p.User)
                .WithMany(u => u.Posts)
                .HasForeignKey(p => p.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // --- CẤU HÌNH MESSAGE ---
            builder.Entity<Message>().ToTable("TruthMessages");

            builder.Entity<Message>()
                .HasOne(m => m.Sender)
                .WithMany()
                .HasForeignKey(m => m.SenderId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Message>()
                .HasOne(m => m.Receiver)
                .WithMany()
                .HasForeignKey(m => m.ReceiverId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Message>()
                .HasOne(m => m.Group)
                .WithMany()
                .HasForeignKey(m => m.GroupId)
                .OnDelete(DeleteBehavior.Cascade);
            builder.Entity<CommentReaction>()
        .HasOne(r => r.User)
        .WithMany() // User có nhiều CommentReaction
        .HasForeignKey(r => r.UserId)
        .OnDelete(DeleteBehavior.Restrict);

            // Khi xóa Comment -> Thì xóa luôn Reaction 
            builder.Entity<CommentReaction>()
                .HasOne(r => r.Comment)
                .WithMany(c => c.Reactions)
                .HasForeignKey(r => r.CommentId)
                .OnDelete(DeleteBehavior.Cascade);
            builder.Entity<Post>()
    .HasOne(p => p.OriginalPost)
    .WithMany() // Một bài gốc có thể được share nhiều lần
    .HasForeignKey(p => p.OriginalPostId)
    .OnDelete(DeleteBehavior.Restrict);
            builder.Entity<PostMedia>()
        .HasOne(m => m.Post)
        .WithMany(p => p.Medias)
        .HasForeignKey(m => m.PostId)
        .OnDelete(DeleteBehavior.Cascade);
            builder.Entity<Notification>()
        .HasOne(n => n.Sender)
        .WithMany()
        .HasForeignKey(n => n.SenderId)
        .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Notification>()
                .HasOne(n => n.Receiver)
                .WithMany()
                .HasForeignKey(n => n.ReceiverId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}