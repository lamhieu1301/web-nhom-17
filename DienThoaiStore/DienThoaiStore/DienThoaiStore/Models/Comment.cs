using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DienThoaiStore.Models
{
    public class Comment
    {
        [Key]
        public int CommentID { get; set; }

        public int ProductID { get; set; }
        public int UserID { get; set; }

        public string DescriptionComment { get; set; }
        public DateTime DateComment { get; set; } = DateTime.Now;

        [Range(1, 5)] // Giúp validation ở mức ứng dụng
        public int? Rating { get; set; } // Dùng int? để cho phép bình luận không có đánh giá

        // Navigation properties
        [ForeignKey("ProductID")]
        public virtual Product Product { get; set; }

        [ForeignKey("UserID")]
        public virtual User User { get; set; }
    }
}