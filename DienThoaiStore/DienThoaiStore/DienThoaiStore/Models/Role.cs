using System.ComponentModel.DataAnnotations;

namespace DienThoaiStore.Models
{
    public class Role
    {
        [Key]
        public int RoleID { get; set; }

        [Required]
        [MaxLength(50)]
        public string RoleName { get; set; }

        // Navigation property for one-to-many relationship
        public virtual ICollection<User> Users { get; set; }
    }
}