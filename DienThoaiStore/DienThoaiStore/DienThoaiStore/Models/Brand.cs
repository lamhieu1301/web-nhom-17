using System.ComponentModel.DataAnnotations;

namespace DienThoaiStore.Models
{
    public class Brand
    {
        [Key]
        public int BrandID { get; set; }

        [Required]
        [MaxLength(100)]
        public string BrandName { get; set; }

        [MaxLength(255)]
        public string LogoUrl { get; set; }

        public virtual ICollection<Product> Products { get; set; }
    }
}