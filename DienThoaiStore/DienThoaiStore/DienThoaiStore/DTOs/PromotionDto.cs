namespace DienThoaiStore.DTOs
{
    public class PromotionDto
    {
        public int PromotionID { get; set; }

        public string PromotionName { get; set; }

        public string DiscountType { get; set; }

        public decimal DiscountValue { get; set; }

        public decimal? MinOrderAmount { get; set; }

        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        public string Description { get; set; }

        public bool StatusPromotion { get; set; }
    }

}