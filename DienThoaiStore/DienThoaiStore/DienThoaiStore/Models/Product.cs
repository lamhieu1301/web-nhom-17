using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DienThoaiStore.Models
{
    public class Product
    {
        [Key]
        public int ProductID { get; set; }

        public int? CategoryID { get; set; } // Nullable foreign key
        public int? BrandID { get; set; }    // Nullable foreign key

        [Required]
        [MaxLength(150)]
        public string ProductName { get; set; }

        [MaxLength(255)]
        public string ImageProduct { get; set; }

        public string DescriptionProduct { get; set; }

        public bool IsFeatured { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation properties
        [ForeignKey("CategoryID")]
        public virtual Category Category { get; set; }

        [ForeignKey("BrandID")]
        public virtual Brand Brand { get; set; }

        public virtual ICollection<ProductVariant> ProductVariants { get; set; }
        public virtual ICollection<ProductImage> ProductImages { get; set; }
        public virtual ICollection<Comment> Comments { get; set; }
    }
}