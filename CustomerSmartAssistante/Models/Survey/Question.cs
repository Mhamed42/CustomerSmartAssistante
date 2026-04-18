using System.ComponentModel.DataAnnotations;

namespace CustomerSmartAssistante.Models.Survey
{
    public class Question
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int QuestionNumber { get; set; }

        [Required]
        [StringLength(500)]
        public string TextArabic { get; set; } = string.Empty;

        [StringLength(500)]
        public string? TextEnglish { get; set; }

        [StringLength(50)]
        public string QuestionType { get; set; } = "SingleChoice"; // SingleChoice, MultiChoice

        public bool IsImportant { get; set; } = false; // Mark important questions (like Q4)

        public bool IsFinal { get; set; } = false; // Mark final questions (like Q15)

        public int DisplayOrder { get; set; }

        public ICollection<SurveyOption>? Options { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}