using exam_system.Common.Enums.Quiz;
using exam_system.Domain.Entities.Quizzes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace exam_system.Persistence.Configurations;

internal class QuizConfiguration : IEntityTypeConfiguration<Quiz>
{
    public void Configure(EntityTypeBuilder<Quiz> builder)
    {
        builder.HasKey(q => q.Id);

        builder.Property(q => q.Title)
               .IsRequired()
               .HasMaxLength(200);

        builder.Property(q => q.Instructions)
               .HasMaxLength(2000);

        builder.Property(q => q.Status)
               .HasConversion(
                    s => s.ToString(),
                    s => (QuizStatus)Enum.Parse(typeof(QuizStatus), s)
               );

        builder.Property(q => q.IsDeleted)
               .HasDefaultValue(false);

        builder.Property(q => q.Duration)
               .IsRequired();

        builder.Property(q => q.PassScore)
               .IsRequired();

        builder.HasOne(q => q.Diploma)
               .WithMany(d => d.Quizzes)
               .HasForeignKey(q => q.DiplomaId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasQueryFilter(q => !q.IsDeleted);
    }
}
