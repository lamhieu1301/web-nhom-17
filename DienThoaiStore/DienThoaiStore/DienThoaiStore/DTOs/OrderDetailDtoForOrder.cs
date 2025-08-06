namespace DienThoaiStore.DTOs
{
    public class OrderDetailDtoForOrder
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public string ImageProduct { get; set; }
        public string VariantInfo { get; set; } // Ví dụ: "Đen, 256GB"
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}