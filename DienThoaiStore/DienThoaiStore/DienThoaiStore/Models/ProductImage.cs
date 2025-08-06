using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DienThoaiStore.Models
{
    public class ProductImage
    {
        [Key]
        public int ImageID { get; set; }
        public int ProductID { get; set; }

        [Required]
        [MaxLength(255)]
        public string ImageUrl { get; set; }

        // Navigation property
        [ForeignKey("ProductID")]
        public virtual Product Product { get; set; }
    }
}