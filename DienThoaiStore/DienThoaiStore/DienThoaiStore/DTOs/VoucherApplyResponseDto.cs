namespace DienThoaiStore.DTOs
{
    public class VoucherApplyResponseDto
    {
        public bool IsValid { get; set; }
        public string Message { get; set; }
        public decimal DiscountAmount { get; set; }
        public string PromotionName { get; set; }
        public int VoucherId { get; set; }
    }
}
