namespace TruthSocial.DTOs
{
    public class GroupViewDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string CoverImageUrl { get; set; }

        public int MemberCount { get; set; } // Tổng số thành viên
        public bool IsJoined { get; set; } // Tôi đã tham gia chưa?
    }
}
