using System.ComponentModel.DataAnnotations;

namespace DienThoaiStore.Models
{
    public class Banner
    {
        [Key]
        public int BannerID { get; set; }

        [MaxLength(255)]
        public string ImageUrl { get; set; }

        [MaxLength(100)]
        public string Title { get; set; }

        [MaxLength(255)]
        public string RedirectLink { get; set; }

        public bool IsActive { get; set; } = true;
    }
}