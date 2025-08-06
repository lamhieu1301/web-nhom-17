using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DienThoaiStore.Models
{
    [Table("Orders")]
    public class Order
    {
        [Key]
        public int OrderID { get; set; }
        public int? UserID { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.Now;
        public int? DeliveryID { get; set; }
        public int? PaymentID { get; set; }
        public int? PromotionID { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }

        [MaxLength(50)]
        public string StatusOrder { get; set; } = "Đang xử lý";

        [MaxLength(100)]
        public string ShippingName { get; set; }
        [MaxLength(20)]
        public string ShippingPhone { get; set; }
        [MaxLength(255)]
        public string ShippingAddress { get; set; }

        // Navigation properties
        [ForeignKey("UserID")]
        public virtual User User { get; set; }
        [ForeignKey("DeliveryID")]
        public virtual Delivery Delivery { get; set; }
        [ForeignKey("PaymentID")]
        public virtual Payment Payment { get; set; }
        [ForeignKey("PromotionID")]
        public virtual Promotion Promotion { get; set; }
        public int? VoucherID { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? DiscountAmount { get; set; }

        [ForeignKey("VoucherID")]
        public virtual Voucher Voucher { get; set; }

        public virtual ICollection<OrderDetail> OrderDetails { get; set; }
    }
}