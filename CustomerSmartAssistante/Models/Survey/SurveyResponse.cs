using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using CustomerSmartAssistante.Models.User;

namespace CustomerSmartAssistante.Models.Survey
{
    public class SurveyResponse
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey(nameof(User))]
        public string UserId { get; set; } = string.Empty;

        public ApplicationUser? User { get; set; }

        [ForeignKey(nameof(Question))]
        public int QuestionId { get; set; }

        public Question? Question { get; set; }

        [ForeignKey(nameof(SelectedOption))]
        public int SelectedOptionId { get; set; }

        public SurveyOption? SelectedOption { get; set; }

        public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
    }
}