using System.ComponentModel.DataAnnotations;

namespace DienThoaiStore.DTOs
{
    public class BrandCreateDto
    {
        [Required(ErrorMessage = "Tên thương hiệu là bắt buộc.")]
        [MaxLength(100)]
        public string BrandName { get; set; }

        [MaxLength(255)]
        public string LogoUrl { get; set; }
    }
}