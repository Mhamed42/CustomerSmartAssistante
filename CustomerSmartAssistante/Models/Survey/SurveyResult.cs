using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using CustomerSmartAssistante.Models.User;

namespace CustomerSmartAssistante.Models.Survey
{
    public class SurveyResult
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey(nameof(User))]
        public string UserId { get; set; } = string.Empty;

        public ApplicationUser? User { get; set; }

        public DateTime CompletedAt { get; set; } = DateTime.UtcNow;

        public ICollection<ProductScore>? ProductScores { get; set; }

        public int? RecommendedProductId { get; set; }

        [ForeignKey(nameof(RecommendedProductId))]
        public Product? RecommendedProduct { get; set; }
    }
}