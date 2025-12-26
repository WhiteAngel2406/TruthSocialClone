using AutoMapper;
using TruthSocial.DTOs;
using TruthSocial.Enum;
using TruthSocial.Model;
namespace TruthSocial.Helpers
{
    public class MappingProfiles : Profile
    {
        public MappingProfiles()
        {
            // Map từ CreatePostDto sang Post
            CreateMap<CreatePostDTO, Post>();

            // Map từ Post sang PostViewDto
            CreateMap<Post, PostViewDto>()
     // 1. Map thông tin cơ bản
     .ForMember(dest => dest.AuthorName, opt => opt.MapFrom(src => src.User.FullName ?? src.User.UserName ?? "Người dùng ẩn danh"))
     .ForMember(dest => dest.AuthorAvatar, opt => opt.MapFrom(src => src.User.AvatarUrl))

     // 2. Map Tên nhóm (SỬA LỖI NULL: Chỉ lấy tên nếu có nhóm)
     .ForMember(dest => dest.GroupName, opt => opt.MapFrom(src => src.Group != null ? src.Group.Name : null))

     // 3. Map các thông số đếm (Xóa dòng lặp TotalReactions)
     .ForMember(dest => dest.TotalReactions, opt => opt.MapFrom(src => src.Reactions.Count))
     .ForMember(dest => dest.TotalComments, opt => opt.MapFrom(src => src.Comments.Count))
     .ForMember(dest => dest.TotalShares, opt => opt.MapFrom(src => src.ShareCount))

     // 4. Map Media (Ảnh/Video của bài hiện tại)
     .ForMember(dest => dest.Medias, opt => opt.MapFrom(src => src.Medias))

     // 5. MAP BÀI VIẾT GỐC (CHO TÍNH NĂNG SHARE)
     .ForMember(dest => dest.OriginalAuthorName, opt => opt.MapFrom(src =>
         src.OriginalPost != null && src.OriginalPost.User != null
         ? (src.OriginalPost.User.FullName ?? src.OriginalPost.User.UserName)
         : null))
     .ForMember(dest => dest.OriginalAuthorAvatar, opt => opt.MapFrom(src =>
         src.OriginalPost != null && src.OriginalPost.User != null
         ? src.OriginalPost.User.AvatarUrl
         : null))
     .ForMember(dest => dest.AuthorId, opt => opt.MapFrom(src => src.UserId))
     .ForMember(dest => dest.OriginalContent, opt => opt.MapFrom(src =>
         src.OriginalPost != null ? src.OriginalPost.Content : null))
    .ForMember(dest => dest.OriginalMedias, opt => opt.MapFrom(src => src.OriginalPost.Medias))
     .ForMember(dest => dest.OriginalMedias, opt => opt.MapFrom(src =>
         src.OriginalPost != null ? src.OriginalPost.Medias : null));

            // Từ Entity -> DTO hiển thị
            CreateMap<User, UserPublicProfileDto>()
                .ForMember(dest => dest.FollowersCount, opt => opt.Ignore()) // Xử lý tay hoặc query riêng
                .ForMember(dest => dest.FollowingCount, opt => opt.Ignore());
            CreateMap<PostMedia, PostMediaDto>()
            .ForMember(dest => dest.Url, opt => opt.MapFrom(src => src.MediaUrl)) // Map MediaUrl -> Url
            .ForMember(dest => dest.Type, opt => opt.MapFrom(src => src.Type == MediaType.Video ? "video" : "image"));

            // Từ DTO sửa đổi -> Entity (Dùng ReverseMap để map ngược lại nếu cần)
            CreateMap<UserEditDto, User>();

            CreateMap<CommentCreateDto, Comment>();

            CreateMap<Comment, CommentViewDto>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.User.FullName))
                .ForMember(dest => dest.UserAvatar, opt => opt.MapFrom(src => src.User.AvatarUrl));

            CreateMap<Group, GroupViewDto>()
                .ForMember(dest => dest.MemberCount, opt => opt.MapFrom(src => src.Members.Count));

            CreateMap<MessageSendDto, Message>();
            CreateMap<Message, MessageViewDto>()
                .ForMember(dest => dest.SenderName, opt => opt.MapFrom(src => src.Sender.FullName))
                .ForMember(dest => dest.SenderAvatar, opt => opt.MapFrom(src => src.Sender.AvatarUrl));

            // --- NOTIFICATION ---
            CreateMap<Notification, NotificationViewDto>()
                .ForMember(dest => dest.ActorAvatar, opt => opt.MapFrom(src => src.Receiver.AvatarUrl));
            // Lưu ý logic: Avatar hiển thị thường là của người TẠO RA thông báo, cần xử lý kỹ ở Controller

            // --- GROUP CREATE ---
            CreateMap<GroupCreateDto, Group>();
        }
    }
}
