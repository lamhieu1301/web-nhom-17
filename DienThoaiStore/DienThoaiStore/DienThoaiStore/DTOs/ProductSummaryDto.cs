namespace DienThoaiStore.DTOs
{
    public class ProductSummaryDto
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public string ImageProduct { get; set; }
        public string BrandName { get; set; }
        public decimal StartingPrice { get; set; } // Giá khởi điểm (giá của biến thể rẻ nhất)
    }
}