using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CustomerSmartAssistante.Models.Survey
{
    public class ProductScore
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey(nameof(SurveyResult))]
        public int SurveyResultId { get; set; }

        public SurveyResult? SurveyResult { get; set; }

        [ForeignKey(nameof(Product))]
        public int ProductId { get; set; }

        public Product? Product { get; set; }

        [Required]
        public int TotalScore { get; set; }

        [Required]
        public int Rank { get; set; }
    }
}