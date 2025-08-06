namespace DienThoaiStore.DTOs
{
    public class ProductVariantDto
    {
        public int VariantID { get; set; }
        public string Color { get; set; }
        public string Storage { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
    }
}