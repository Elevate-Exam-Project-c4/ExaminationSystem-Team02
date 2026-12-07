using exam_system.Domain.Entities.Questions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace exam_system.Persistence.Configurations
{
    public class QuizQuestionConfiguration : IEntityTypeConfiguration<QuizQuestion>
    {
        public void Configure(EntityTypeBuilder<QuizQuestion> builder)
        {
            builder.ToTable("QuizQuestions", table =>
            {
                table.HasCheckConstraint(
                    "CK_QuizQuestions_OrderIndex",
                    "[OrderIndex] >= 0");
            });

            builder.HasKey(qq => new
            {
                qq.QuizId,
                qq.QuestionId
            });

            builder.Property(qq => qq.OrderIndex)
                   .IsRequired()
                   .HasDefaultValue(0);

            builder.Property(qq => qq.IsDeleted)
                   .HasDefaultValue(false);

            builder.HasOne(qq => qq.Quiz)
                    .WithMany(q => q.QuizQuestions)
                    .HasForeignKey(qq => qq.QuizId)
                    .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(qq => qq.Question)
                   .WithMany(q => q.QuizQuestions)
                   .HasForeignKey(qq => qq.QuestionId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(qq => new
            {
                qq.QuestionId,
                qq.IsDeleted
            });

            builder.HasIndex(qq => new
            {
                qq.QuizId,
                qq.OrderIndex
            })
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

            builder.HasQueryFilter(qq => !qq.IsDeleted);
        }
    }
}
