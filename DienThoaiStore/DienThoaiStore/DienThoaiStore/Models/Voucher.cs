using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using DienThoaiStore.Models.Enums;

namespace DienThoaiStore.Models
{
    public class Voucher
    {
        public int VoucherID { get; set; }

        public string Code { get; set; }

        public int PromotionID { get; set; }

        public int Quantity { get; set; }

        public bool IsActive { get; set; }

        // ✅ THÊM virtual:
        public virtual Promotion Promotion { get; set; }

        public virtual ICollection<UserVoucher> UserVouchers { get; set; }
    }

}
