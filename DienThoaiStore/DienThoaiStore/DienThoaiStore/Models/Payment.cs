using System.ComponentModel.DataAnnotations;

namespace DienThoaiStore.Models
{
    public class Payment
    {
        [Key]
        public int PaymentID { get; set; }

        [Required]
        [MaxLength(100)]
        public string PaymentName { get; set; }

        public virtual ICollection<Order> Orders { get; set; }
    }
}