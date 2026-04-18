using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CustomerSmartAssistante.Models.Survey
{
    public class SurveyOption
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey(nameof(Question))]
        public int QuestionId { get; set; }

        public Question? Question { get; set; }

        [Required]
        [StringLength(500)]
        public string TextArabic { get; set; } = string.Empty;

        [StringLength(500)]
        public string? TextEnglish { get; set; }

        public int DisplayOrder { get; set; }

        public ICollection<OptionScore>? Scores { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}