namespace DienThoaiStore.DTOs
{
    public class CommentDto
    {
        public int CommentID { get; set; }
        public int ProductID { get; set; }
        public int UserID { get; set; }
        public string UserName { get; set; } // Hiển thị tên người bình luận
        public string DescriptionComment { get; set; }
        public DateTime DateComment { get; set; }
        public int? Rating { get; set; }
    }
}