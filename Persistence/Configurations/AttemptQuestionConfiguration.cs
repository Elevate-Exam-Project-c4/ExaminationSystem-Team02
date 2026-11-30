using exam_system.Domain.Entities.Attempts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace exam_system.Persistence.Configurations
{
    public class AttemptQuestionConfiguration : IEntityTypeConfiguration<AttemptQuestion>
    {
        public void Configure(EntityTypeBuilder<AttemptQuestion> builder)
        {
            builder.HasKey(aq => new
            {
                aq.AttemptId,
                aq.QuestionId
            });

            // Properties

            builder.Property(aq => aq.Text)
                   .HasMaxLength(2000)
                   .IsRequired();

            builder.Property(aq => aq.Explanation)
                   .HasMaxLength(2000)
                   .IsRequired(false);

            builder.Property(aq => aq.OrderIndex)
                   .IsRequired();

            builder.Property(aq => aq.CreatedAt)
                   .HasColumnType("datetime2")
                   .IsRequired();

            builder.Property(aq => aq.UpdatedAt)
                   .HasColumnType("datetime2")
                   .IsRequired();

            // Relationships

            builder.HasOne(aq => aq.Attempt)
                   .WithMany(a => a.AttemptQuestions)
                   .HasForeignKey(aq => aq.AttemptId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(aq => aq.Question)
                   .WithMany()
                   .HasForeignKey(aq => aq.QuestionId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Indexes

            builder.HasIndex(aq => new
            {
                aq.AttemptId,
                aq.OrderIndex
            })
            .IsUnique();

            // Check Constraints

            builder.ToTable("AttemptQuestions", table =>
            {
                table.HasCheckConstraint(
                    "CK_AttemptQuestions_OrderIndex",
                    "[OrderIndex] >= 0");
            });
        }
    }
}
