using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DienThoaiStore.Models
{
    [Table("Users")] // Chỉ định tên bảng rõ ràng
    public class User
    {
        [Key]
        public int UserID { get; set; }

        public int RoleID { get; set; }

        [Required]
        [MaxLength(100)]
        public string UserName { get; set; }

        [MaxLength(100)]
        public string FullName { get; set; }

        [Required]
        [MaxLength(255)]
        public string Pass { get; set; } // Sẽ được hash trước khi lưu

        [Required]
        [MaxLength(150)]
        public string Email { get; set; }

        [MaxLength(20)]
        public string Phone { get; set; }

        [MaxLength(255)]
        public string? Address { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation properties
        [ForeignKey("RoleID")]
        public virtual Role Role { get; set; }
        public virtual ICollection<Order> Orders { get; set; }
        public virtual ICollection<CartItem> CartItems { get; set; }
        public virtual ICollection<Comment> Comments { get; set; }
        public virtual ICollection<UserVoucher> UserVouchers { get; set; }
    }
}