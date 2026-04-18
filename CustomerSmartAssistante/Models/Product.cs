using System.ComponentModel.DataAnnotations;

namespace CustomerSmartAssistante.Models.Survey
{
    public class Product
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(10)]
        public string Code { get; set; } = string.Empty; // P01, P02, etc.

        [Required]
        [StringLength(100)]
        public string NameArabic { get; set; } = string.Empty;

        [StringLength(100)]
        public string? NameEnglish { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}