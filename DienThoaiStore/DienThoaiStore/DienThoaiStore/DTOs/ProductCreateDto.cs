using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DienThoaiStore.DTOs
{
    /// <summary>
    /// Data Transfer Object để nhận dữ liệu khi tạo hoặc cập nhật một sản phẩm.
    /// Chứa các thông tin cần thiết mà client phải cung cấp.
    /// </summary>
    public class ProductCreateDto
    {
        [Required(ErrorMessage = "Tên sản phẩm là bắt buộc.")]
        [MaxLength(150, ErrorMessage = "Tên sản phẩm không được vượt quá 150 ký tự.")]
        public string ProductName { get; set; }

        public string DescriptionProduct { get; set; }

        [MaxLength(255, ErrorMessage = "Đường dẫn ảnh không được vượt quá 255 ký tự.")]
        public string ImageProduct { get; set; }

        public bool IsFeatured { get; set; } = false;

        [Required(ErrorMessage = "Vui lòng chọn loại sản phẩm.")]
        [Range(1, int.MaxValue, ErrorMessage = "ID loại sản phẩm không hợp lệ.")]
        public int CategoryID { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn thương hiệu.")]
        [Range(1, int.MaxValue, ErrorMessage = "ID thương hiệu không hợp lệ.")]
        public int BrandID { get; set; }

        /// <summary>
        /// Danh sách các biến thể của sản phẩm (màu sắc, dung lượng...).
        /// Ít nhất phải có một biến thể khi tạo sản phẩm.
        /// </summary>
        [MinLength(1, ErrorMessage = "Sản phẩm phải có ít nhất một biến thể.")]
        public List<ProductVariantCreateDto> Variants { get; set; } = new List<ProductVariantCreateDto>();
    }
}