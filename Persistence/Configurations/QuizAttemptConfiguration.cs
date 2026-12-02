using exam_system.Common.Enums.Attempt;
using exam_system.Domain.Entities.Quizzes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace exam_system.Persistence.Configurations;

internal class QuizAttemptConfiguration : IEntityTypeConfiguration<QuizAttempt>
{
    public void Configure(EntityTypeBuilder<QuizAttempt> builder)
    {
        builder.HasKey(a => a.Id);

        builder.Property(a => a.Status)
       .HasConversion(
           status => ConvertStatusToString(status),
           value => ConvertStringToStatus(value))
       .HasMaxLength(20)
       .HasDefaultValue(AttemptStatus.InProgress)
       .IsRequired();

        builder.Property(a => a.StartTime)
               .HasColumnType("datetime2")
               .IsRequired();

        builder.Property(a => a.Deadline)
               .HasColumnType("datetime2")
               .IsRequired();

        builder.Property(a => a.SubmittedAt)
               .HasColumnType("datetime2")
               .IsRequired(false);


        builder.Property(a => a.CurrentQuestionIndex)
               .HasDefaultValue(0)
               .IsRequired();

        builder.Property(a => a.NavigationVersion)
               .HasDefaultValue(0)
               .IsConcurrencyToken()
               .IsRequired();

        builder.Property(a => a.Score)
               .HasPrecision(5, 2)
               .IsRequired(false);

        builder.Property(a => a.Passed)
               .IsRequired(false);

        builder.Property(a => a.QuizTitleSnapshot)
               .HasMaxLength(200)
               .IsRequired();

        builder.Property(a => a.PassScoreSnapshot)
               .HasPrecision(5, 2)
               .IsRequired();


        builder.Property(a => a.IsDeleted)
               .HasDefaultValue(false);

        builder.HasQueryFilter(a => !a.IsDeleted);


        builder.HasOne(a => a.Quiz)
               .WithMany(q => q.QuizAttempts)
               .HasForeignKey(a => a.QuizId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(a => a.Student)
               .WithMany(u => u.QuizAttempts)
               .HasForeignKey(a => a.StudentId)
               .OnDelete(DeleteBehavior.Restrict);
     
        builder.HasIndex(a => a.StudentId)
               .IsUnique()
               .HasFilter(
                   "[Status] = 'in_progress' AND [IsDeleted] = 0");

        builder.HasIndex(a => new
        {
            a.StudentId,
            a.QuizId
        });

        builder.HasIndex(a => new
        {
            a.QuizId,
            a.Status,
            a.Deadline
        });

        builder.HasIndex(a => new
        {
            a.StudentId,
            a.SubmittedAt
        });

        builder.HasIndex(a => new
        {
            a.Status,
            a.Deadline
        });

        builder.ToTable("QuizAttempts", table =>
        {
            table.HasCheckConstraint(
                "CK_QuizAttempts_Deadline",
                "[Deadline] > [StartTime]");

            table.HasCheckConstraint(
                "CK_QuizAttempts_Status",
                "[Status] IN ('in_progress', 'submitted', 'timed_out')");

            table.HasCheckConstraint(
                "CK_QuizAttempts_Score",
                "[Score] IS NULL OR " +
                "([Score] >= 0 AND [Score] <= 100)");

            table.HasCheckConstraint(
                "CK_QuizAttempts_PassScoreSnapshot",
                "[PassScoreSnapshot] >= 0 AND " +
                "[PassScoreSnapshot] <= 100");

            table.HasCheckConstraint(
                "CK_QuizAttempts_CurrentQuestionIndex",
                "[CurrentQuestionIndex] >= 0");

            table.HasCheckConstraint(
                "CK_QuizAttempts_NavigationVersion",
                "[NavigationVersion] >= 0");

            table.HasCheckConstraint(
                "CK_QuizAttempts_Finalization",
                """
                
                (
                    [Status] = 'in_progress'
                    AND [SubmittedAt] IS NULL
                    AND [Score] IS NULL
                    AND [Passed] IS NULL
                )
                OR
                (
                    [Status] IN ('submitted', 'timed_out')
                    AND [SubmittedAt] IS NOT NULL
                    AND [Score] IS NOT NULL
                    AND [Passed] IS NOT NULL
                )
                
                """);
        });
    }
    private static string ConvertStatusToString(
    AttemptStatus status)
    {
        return status switch
        {
            AttemptStatus.InProgress => "in_progress",
            AttemptStatus.Submitted => "submitted",
            AttemptStatus.TimedOut => "timed_out",

            _ => throw new ArgumentOutOfRangeException(
                nameof(status))
        };
    }

    private static AttemptStatus ConvertStringToStatus(
        string value)
    {
        return value switch
        {
            "in_progress" => AttemptStatus.InProgress,
            "submitted" => AttemptStatus.Submitted,
            "timed_out" => AttemptStatus.TimedOut,

            _ => throw new ArgumentOutOfRangeException(
                nameof(value))
        };
    }
}
