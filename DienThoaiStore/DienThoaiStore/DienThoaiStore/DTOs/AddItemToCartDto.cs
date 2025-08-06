using System.ComponentModel.DataAnnotations;

namespace DienThoaiStore.DTOs
{
    // DTO để nhận dữ liệu khi thêm sản phẩm vào giỏ
    public class AddItemToCartDto
    {
        [Required]
        [Range(1, int.MaxValue)]
        public int VariantID { get; set; }

        [Required]
        [Range(1, 100)]
        public int Quantity { get; set; }
    }
}