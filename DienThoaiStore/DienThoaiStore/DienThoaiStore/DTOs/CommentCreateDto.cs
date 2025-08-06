using System.ComponentModel.DataAnnotations;
namespace DienThoaiStore.DTOs
{
    public class CommentCreateDto
    {
        public int ProductID { get; set; }
        public string DescriptionComment { get; set; }
        public int? Rating { get; set; }
    }
}