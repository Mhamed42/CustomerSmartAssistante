using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CustomerSmartAssistante.Models.Survey
{
    public class OptionScore
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey(nameof(SurveyOption))]
        public int OptionId { get; set; }

        public SurveyOption? SurveyOption { get; set; }

        [ForeignKey(nameof(Product))]
        public int ProductId { get; set; }

        public Product? Product { get; set; }

        [Required]
        public int Score { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}