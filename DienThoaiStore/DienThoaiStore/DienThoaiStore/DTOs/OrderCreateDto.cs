using System.ComponentModel.DataAnnotations;

namespace DienThoaiStore.DTOs
{
    /// <summary>
    /// DTO để nhận dữ liệu từ client khi thực hiện checkout.
    /// Logic nghiệp vụ sẽ lấy các sản phẩm từ giỏ hàng của user trong DB.
    /// </summary>
    public class OrderCreateDto
    {
        [Required(ErrorMessage = "Vui lòng nhập tên người nhận.")]
        public string ShippingName { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập số điện thoại người nhận.")]
        public string ShippingPhone { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập địa chỉ giao hàng.")]
        public string ShippingAddress { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn phương thức giao hàng.")]
        public int DeliveryID { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn phương thức thanh toán.")]
        public int PaymentID { get; set; }

        // Các trường này không bắt buộc, người dùng có thể không có promotion hoặc voucher
        public int? PromotionID { get; set; }
        public int? VoucherId { get; set; }
        public string? VoucherCode { get; set; } // Dùng string? để cho phép null

        // Chúng ta không cần trường "Items" ở đây vì chúng ta sẽ lấy từ giỏ hàng trong DB.
        // public List<CartItemDtoForOrder> Items { get; set; }
    }
}