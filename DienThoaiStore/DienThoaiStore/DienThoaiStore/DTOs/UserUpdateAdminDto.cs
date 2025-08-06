using System.ComponentModel.DataAnnotations;
namespace DienThoaiStore.DTOs
{
    public class UserUpdateAdminDto
    {
        [Required]
        public string FullName { get; set; }
        [Required]
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        [Required]
        public int RoleID { get; set; } // Admin có thể thay đổi RoleID
    }
}