using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DienThoaiStore.Models
{
    public class Delivery
    {
        [Key]
        public int DeliveryID { get; set; }

        [Required]
        [MaxLength(100)]
        public string DeliveryName { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal DeliveryCost { get; set; } = 0;

        public virtual ICollection<Order> Orders { get; set; }
    }
}