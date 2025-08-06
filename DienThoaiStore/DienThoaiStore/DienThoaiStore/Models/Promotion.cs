using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using DienThoaiStore.Models.Enums;

namespace DienThoaiStore.Models
{
    public class Promotion
    {
        [Key]
        public int PromotionID { get; set; }

        [Required]
        [MaxLength(100)]
        public string PromotionName { get; set; }

        public DiscountType DiscountType { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal DiscountValue { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? MinOrderAmount { get; set; }

        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        [MaxLength(300)]
        public string Description { get; set; }

        public bool StatusPromotion { get; set; } = true;

        public virtual ICollection<Order>? Orders { get; set; } = new List<Order>();
        public virtual ICollection<Voucher>? Vouchers { get; set; } = new List<Voucher>();
    }
}


