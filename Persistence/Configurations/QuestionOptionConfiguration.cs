using exam_system.Domain.Entities.Questions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace exam_system.Persistence.Configurations;

internal class QuestionOptionConfiguration
    : IEntityTypeConfiguration<QuestionOption>
{
    public void Configure(EntityTypeBuilder<QuestionOption> builder)
    {
        builder.HasKey(x => new
        {
            x.QuestionId,
            x.AnswerOptionId
        });

        // Properties
        builder.Property(x => x.IsCorrect)
               .IsRequired();

        builder.Property(x => x.OrderIndex)
               .IsRequired();

        builder.Property(x => x.CreatedAt)
               .IsRequired();

        builder.Property(x => x.UpdatedAt)
               .IsRequired();

        builder.Property(x => x.DeletedAt)
               .IsRequired(false);

        builder.Property(x => x.IsDeleted)
               .HasDefaultValue(false);

        // Relationship with Question
        builder.HasOne(x => x.Question)
               .WithMany()
               .HasForeignKey(x => x.QuestionId)
               .OnDelete(DeleteBehavior.Restrict);

        // Relationship with AnswerOption
        builder.HasOne(x => x.AnswerOption)
               .WithMany()
               .HasForeignKey(x => x.AnswerOptionId)
               .OnDelete(DeleteBehavior.Restrict);

        // Global Query Filter
        builder.HasQueryFilter(x => !x.IsDeleted);

        // Index for linked option lookup
        builder.HasIndex(x => new
        {
            x.AnswerOptionId,
            x.IsDeleted
        });

        // Only one active correct option per question
        builder.HasIndex(x => x.QuestionId)
               .IsUnique()
               .HasFilter("[IsCorrect] = 1 AND [IsDeleted] = 0");

        // OrderIndex must be non-negative
        builder.ToTable(t =>
        {
            t.HasCheckConstraint(
                "CK_QuestionOption_OrderIndex",
                "[OrderIndex] >= 0");
        });
    }
}