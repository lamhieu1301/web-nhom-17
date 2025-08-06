namespace DienThoaiStore.DTOs
{
    public class OrderStatisticDto
    {
        public DateTime Date { get; set; }   // Ngày (hoặc tháng/năm tùy grouping)
        public int TotalOrders { get; set; } // Tổng số đơn hàng
        public decimal TotalAmount { get; set; } // Tổng tiền
    }
}
