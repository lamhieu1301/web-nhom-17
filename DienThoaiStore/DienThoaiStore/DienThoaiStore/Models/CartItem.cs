using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DienThoaiStore.Models
{
    public class CartItem
    {
        [Key]
        public int CartItemID { get; set; }

        public int UserID { get; set; }
        public int VariantID { get; set; }
        public int Quantity { get; set; }
        public DateTime AddedDate { get; set; } = DateTime.Now;

        // Navigation properties
        [ForeignKey("UserID")]
        public virtual User User { get; set; }

        [ForeignKey("VariantID")]
        public virtual ProductVariant ProductVariant { get; set; }
    }
}