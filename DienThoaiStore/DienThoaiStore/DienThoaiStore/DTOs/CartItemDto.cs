namespace DienThoaiStore.DTOs
{
    // DTO để hiển thị một item trong giỏ hàng
    public class CartItemDto
    {
        public int CartItemID { get; set; }
        public int ProductID { get; set; }
        public int VariantID { get; set; }
        public string ProductName { get; set; }
        public string ImageProduct { get; set; }
        public string Color { get; set; }
        public string Storage { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public decimal TotalPrice => Quantity * Price; // Thuộc tính tính toán
    }
}