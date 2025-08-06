namespace DienThoaiStore.DTOs
{
    public class OrderSummaryDto
    {
        public int OrderID { get; set; }
        public DateTime OrderDate { get; set; }
        public string CustomerName { get; set; } // Lấy từ User.FullName hoặc ShippingName
        public decimal TotalAmount { get; set; }
        public string StatusOrder { get; set; }
    }
}