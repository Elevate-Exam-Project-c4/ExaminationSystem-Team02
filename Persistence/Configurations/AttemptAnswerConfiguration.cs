using exam_system.Domain.Entities.Attempts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace exam_system.Persistence.Configurations;

internal class AttemptAnswerConfiguration : IEntityTypeConfiguration<AttemptAnswer>
{
    public void Configure(EntityTypeBuilder<AttemptAnswer> builder)
    {
        builder.HasKey(a => a.Id);

        builder.Property(a => a.SelectedOptionId)
               .IsRequired(false);

        builder.Property(a => a.IsCorrect)
               .IsRequired(false);

        builder.Property(a => a.AnsweredAt)
               .HasColumnType("datetime2")
               .IsConcurrencyToken()
               .IsRequired();

        builder.Property(a => a.IsDeleted)
               .HasDefaultValue(false);

        builder.HasOne(a => a.Attempt)
               .WithMany(a => a.AttemptAnswers)
               .HasForeignKey(a => a.AttemptId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(a => a.AttemptQuestion)
               .WithOne(aq => aq.AttemptAnswer)
               .HasForeignKey<AttemptAnswer>(a => new
               {
                   a.AttemptId,
                   a.QuestionId
               })
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(a => a.SelectedOption)
               .WithMany()
               .HasForeignKey(a => new
               {
                   a.AttemptId,
                   a.QuestionId,
                   a.SelectedOptionId
               })
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(a => new
        {
            a.AttemptId,
            a.QuestionId
        })
              .IsUnique();

        builder.HasQueryFilter(a => !a.IsDeleted);

        builder.ToTable("AttemptAnswers");
    }
}
