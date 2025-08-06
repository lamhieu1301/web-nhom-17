using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DienThoaiStore.Models
{
    public class UserVoucher
    {
        [Key]
        public int UserVoucherID { get; set; }

        public int UserID { get; set; }
        public int VoucherID { get; set; }

        public bool IsUsed { get; set; } = false;

        public DateTime? UsedDate { get; set; } // MỚI

        [ForeignKey("UserID")]
        public virtual User User { get; set; }
       

        [ForeignKey("VoucherID")]
        public virtual Voucher Voucher { get; set; }
    }
}