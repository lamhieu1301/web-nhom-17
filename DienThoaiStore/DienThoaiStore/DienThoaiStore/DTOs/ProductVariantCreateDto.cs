using System.ComponentModel.DataAnnotations;

namespace DienThoaiStore.DTOs
{
    /// <summary>
    /// Data Transfer Object để nhận dữ liệu khi tạo hoặc cập nhật một biến thể sản phẩm.
    /// Thường được dùng như một phần của ProductCreateDto.
    /// </summary>
    public class ProductVariantCreateDto
    {
       
        public int? VariantID { get; set; }

        [Required(ErrorMessage = "Màu sắc là bắt buộc.")]
        [MaxLength(50)]
        public string Color { get; set; }

        [Required(ErrorMessage = "Dung lượng lưu trữ là bắt buộc.")]
        [MaxLength(50)]
        public string Storage { get; set; }

        [Required(ErrorMessage = "Giá bán là bắt buộc.")]
        [Range(0, double.MaxValue, ErrorMessage = "Giá bán phải là một số không âm.")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Số lượng tồn kho là bắt buộc.")]
        [Range(0, int.MaxValue, ErrorMessage = "Số lượng tồn kho phải là một số không âm.")]
        public int Stock { get; set; }
    }
}