using System;
using System.ComponentModel.DataAnnotations;

namespace DienThoaiStore.DTOs
{
    public class PromotionCreateDto
    {
        public string PromotionName { get; set; } = string.Empty;

        public string DiscountType { get; set; } = "Amount"; // "Percent" hoặc "Amount"

        public decimal DiscountValue { get; set; }

        public decimal? MinOrderAmount { get; set; }

        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        public string Description { get; set; } = string.Empty;

        public bool StatusPromotion { get; set; } = true;
    }
}