using exam_system.Domain.Entities.Attempts;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Persistence.Configurations
{
    public class AttemptQuestionOptionConfiguration:IEntityTypeConfiguration<AttemptQuestionOption>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<AttemptQuestionOption> builder)
        {
            builder.HasKey(aqo => new
            {
                aqo.AttemptId,
                aqo.QuestionId,
                aqo.OptionId
            });

            builder.Property(aqo => aqo.Text)
                   .HasMaxLength(1000)
                   .IsRequired();

            builder.Property(aqo => aqo.IsCorrect)
                   .IsRequired();

            builder.Property(aqo => aqo.OrderIndex)
                   .IsRequired();

            builder.Property(aqo => aqo.CreatedAt)
                   .HasColumnType("datetime2")
                   .IsRequired();

            builder.Property(aqo => aqo.UpdatedAt)
                   .HasColumnType("datetime2")
                   .IsRequired();

            builder.HasOne(aqo => aqo.AttemptQuestion)
                   .WithMany(aq => aq.AttemptQuestionOptions)
                   .HasForeignKey(aqo => new
                   {
                       aqo.AttemptId,
                       aqo.QuestionId
                   })
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(aqo => aqo.Option)
                   .WithMany()
                   .HasForeignKey(aqo => aqo.OptionId)
                   .OnDelete(DeleteBehavior.Restrict);


            builder.HasIndex(aqo => new
            {
                aqo.AttemptId,
                aqo.QuestionId,
                aqo.OrderIndex
            })
            .IsUnique();

            builder.HasIndex(aqo => new
            {
                aqo.AttemptId,
                aqo.QuestionId
            })
            .IsUnique()
            .HasFilter("[IsCorrect] = 1");

            builder.ToTable("AttemptQuestionOptions", table =>
            {
                table.HasCheckConstraint(
                    "CK_AttemptQuestionOptions_OrderIndex",
                    "[OrderIndex] >= 0");
            });
        }
    }
}
