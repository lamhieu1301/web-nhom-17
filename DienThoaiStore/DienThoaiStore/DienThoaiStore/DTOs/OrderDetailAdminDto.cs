namespace DienThoaiStore.DTOs
{
    public class OrderDetailAdminDto
    {
        public int OrderID { get; set; }
        public DateTime OrderDate { get; set; }
        public string StatusOrder { get; set; }
        public decimal TotalAmount { get; set; }

        // Thông tin khách hàng
        public int? UserID { get; set; }
        public string UserName { get; set; }

        // Thông tin giao hàng
        public string ShippingName { get; set; }
        public string ShippingPhone { get; set; }
        public string ShippingAddress { get; set; }
        public string DeliveryMethod { get; set; } // Tên phương thức giao hàng

        // Thông tin thanh toán
        public string PaymentMethod { get; set; } // Tên phương thức thanh toán
        public int? VoucherID { get; set; }
        public decimal DeliveryCost { get; set; }
        public string VoucherCode { get; set; } = "Không sử dụng";
        public string DiscountType { get; set; } // "Phần trăm" hoặc "Tiền mặt"
        public decimal DiscountValue { get; set; }
        public decimal DiscountAmount { get; set; } // không nullable để dễ xử lý phía frontend

        // Thông tin khuyến mãi
        public string PromotionName { get; set; }

        // Danh sách sản phẩm trong đơn
        public List<OrderDetailDtoForOrder> OrderItems { get; set; }
    }
}