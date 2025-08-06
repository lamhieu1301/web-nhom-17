using System;
using DienThoaiStore.Models.Enums;
namespace DienThoaiStore.DTOs
{
    public class VoucherDto
    {
        public int VoucherID { get; set; }

        public string Code { get; set; }

        public int PromotionID { get; set; }

        public string PromotionName { get; set; }
        public string Description { get; set; }
        public int Quantity { get; set; }

        public bool IsActive { get; set; }

        // ⚠️ Thêm các trường sau để fix lỗi:
        public string DiscountType { get; set; }
        public decimal DiscountValue { get; set; }
        public decimal? MinOrderAmount { get; set; }

        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }

}
