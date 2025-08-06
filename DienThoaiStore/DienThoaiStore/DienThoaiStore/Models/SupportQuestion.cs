using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DienThoaiStore.Models
{
    public class SupportQuestion
    {
        [Key]
        public int QuestionID { get; set; }

        [Required]
        public int UserID { get; set; }

        [Required]
        public string Title { get; set; }

        [Required]
        public string Content { get; set; }

        public string? Answer { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime? AnsweredAt { get; set; }

        // Navigation property
        public virtual User? User { get; set; }
    }
}
