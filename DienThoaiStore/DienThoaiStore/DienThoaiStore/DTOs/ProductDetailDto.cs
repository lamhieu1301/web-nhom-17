namespace DienThoaiStore.DTOs
{
    public class ProductDetailDto
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public string DescriptionProduct { get; set; }
        public string ImageProduct { get; set; }
        public bool IsFeatured { get; set; }
        public DateTime CreatedAt { get; set; }

        // Dữ liệu từ các bảng liên quan
        public string CategoryName { get; set; }
        public string BrandName { get; set; }

        // Danh sách các đối tượng DTO con
        public List<ProductVariantDto> Variants { get; set; }
        public List<ProductImageDto> Images { get; set; }
    }
}