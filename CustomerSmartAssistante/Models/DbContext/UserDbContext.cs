using CustomerSmartAssistante.Models.User;
using CustomerSmartAssistante.Models.Survey;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CustomerSmartAssistante.Models.DbContext
{
    public class UserDbContext : IdentityDbContext<ApplicationUser>
    {
        public UserDbContext(DbContextOptions<UserDbContext> options) : base(options)
        {
        }

        public DbSet<OtpRecord> OtpRecords { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Question> Questions { get; set; }
        public DbSet<SurveyOption> SurveyOptions { get; set; }
        public DbSet<OptionScore> OptionScores { get; set; }
        public DbSet<SurveyResponse> SurveyResponses { get; set; }
        public DbSet<SurveyResult> SurveyResults { get; set; }
        public DbSet<ProductScore> ProductScores { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<ApplicationUser>(entity =>
            {
                entity.Property(e => e.NationalId).HasMaxLength(20);
            });

            builder.Entity<OtpRecord>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.PhoneNumber).IsRequired();
                entity.Property(e => e.OtpCode).IsRequired().HasMaxLength(6);
                entity.Property(e => e.Email).HasMaxLength(100);
                entity.HasIndex(e => e.PhoneNumber);
                entity.HasIndex(e => e.ExpiresAt);
            });

            builder.Entity<OptionScore>(entity =>
            {
                entity.HasOne(e => e.SurveyOption)
                    .WithMany(o => o.Scores)
                    .HasForeignKey(e => e.OptionId);

                entity.HasOne(e => e.Product);
            });

            builder.Entity<SurveyResponse>(entity =>
            {
                entity.HasOne(e => e.User)
                    .WithMany()
                    .HasForeignKey(e => e.UserId);
                
                entity.HasIndex(e => new { e.UserId, e.QuestionId });
            });

            builder.Entity<SurveyResult>(entity =>
            {
                entity.HasOne(e => e.User)
                    .WithMany()
                    .HasForeignKey(e => e.UserId);
            });

            builder.Entity<ProductScore>(entity =>
            {
                entity.HasOne(e => e.SurveyResult)
                    .WithMany(r => r.ProductScores)
                    .HasForeignKey(e => e.SurveyResultId);
            });
        }
    }
}
