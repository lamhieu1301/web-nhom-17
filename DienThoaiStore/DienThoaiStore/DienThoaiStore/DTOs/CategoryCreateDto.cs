using System.ComponentModel.DataAnnotations;

namespace DienThoaiStore.DTOs
{
    public class CategoryCreateDto
    {
        [Required(ErrorMessage = "Tên loại sản phẩm là bắt buộc.")]
        [MaxLength(100)]
        public string CategoryName { get; set; }
    }
}