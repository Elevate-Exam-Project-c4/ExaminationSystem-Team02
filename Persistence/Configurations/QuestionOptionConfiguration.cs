using exam_system.Domain.Entities.Questions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace exam_system.Persistence.Configurations
{
    public class QuestionOptionConfiguration : IEntityTypeConfiguration<QuestionOption>
    {
        public void Configure(EntityTypeBuilder<QuestionOption> builder)
        {
            builder.ToTable("QuestionOptions", table =>
            {
                table.HasCheckConstraint(
                    "CK_QuestionOptions_OrderIndex",
                    "[OrderIndex] >= 0");
            });

            builder.HasKey(qo => new
            {
                qo.QuestionId,
                qo.OptionId
            });

            builder.Property(qo => qo.IsCorrect)
                   .HasDefaultValue(false);

            builder.Property(qo => qo.OrderIndex)
                   .IsRequired()
                   .HasDefaultValue(0);

            builder.Property(qo => qo.IsDeleted)
                   .HasDefaultValue(false);

            builder.HasOne(qo => qo.Question)
                   .WithMany(q => q.QuestionOptions)
                   .HasForeignKey(qo => qo.QuestionId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(qo => qo.Option)
                   .WithMany(o => o.QuestionOptions)
                   .HasForeignKey(qo => qo.OptionId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(qo => new
            {
                qo.OptionId,
                qo.IsDeleted
            });

            builder.HasIndex(qo => qo.QuestionId)
                   .IsUnique()
                   .HasFilter(
                       "[IsCorrect] = 1 AND [IsDeleted] = 0");

            builder.HasIndex(qo => new
            {
                qo.QuestionId,
                qo.OrderIndex
            })
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

            builder.HasQueryFilter(qo => !qo.IsDeleted);
        }
    }
}
