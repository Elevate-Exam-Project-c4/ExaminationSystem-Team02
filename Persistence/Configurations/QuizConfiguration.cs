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

        builder.Property(q => q.StartDate)
               .HasColumnType("datetimeoffset")
               .IsRequired();

        builder.Property(q => q.EndDate)
               .HasColumnType("datetimeoffset")
               .IsRequired();

        builder.Property(q => q.DurationMinutes)
               .IsRequired();

        builder.Property(q => q.PassScore)
               .HasPrecision(5, 2)
               .HasDefaultValue(60.00m)
               .HasSentinel(60.00m)
               .IsRequired();

        builder.Property(q => q.MaxAttempts)
               .IsRequired(false);

        builder.Property(q => q.Status)
               .HasConversion(
                   status => status.ToString().ToLowerInvariant(),
                   value => Enum.Parse<QuizStatus>(value, true))
               .HasMaxLength(20)
               .HasDefaultValue(QuizStatus.Draft)
               .IsRequired();

        builder.Property(q => q.PublishedAt)
               .HasColumnType("datetime2")
               .IsRequired(false);

        builder.Property(q => q.IsDeleted)
               .HasDefaultValue(false);

        builder.HasOne(q => q.Diploma)
               .WithMany(d => d.Quizzes)
               .HasForeignKey(q => q.DiplomaId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(q => new
        {
            q.DiplomaId,
            q.Status,
            q.IsDeleted
        });

        builder.ToTable("Quizzes", table =>
        {
            table.HasCheckConstraint(
                "CK_Quizzes_DateRange",
                "[EndDate] > [StartDate]");

            table.HasCheckConstraint(
                "CK_Quizzes_DurationMinutes",
                "[DurationMinutes] > 0");

            table.HasCheckConstraint(
                "CK_Quizzes_PassScore",
                "[PassScore] >= 0 AND [PassScore] <= 100");

            table.HasCheckConstraint(
                "CK_Quizzes_MaxAttempts",
                "[MaxAttempts] IS NULL OR [MaxAttempts] > 0");

            table.HasCheckConstraint(
                "CK_Quizzes_Status",
                "[Status] IN ('draft', 'published')");
        });

        
        builder.HasQueryFilter(q => !q.IsDeleted);
    }
}
