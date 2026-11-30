using exam_system.Domain.Entities.Questions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace exam_system.Persistence.Configurations;

internal class QuestionConfiguration : IEntityTypeConfiguration<Question>
{
    public void Configure(EntityTypeBuilder<Question> builder)
    {
        builder.ToTable("Questions");

        builder.HasKey(q => q.Id);

        builder.Property(q => q.QuestionText)
               .HasColumnName("Text")
               .IsRequired()
               .HasMaxLength(2000);

        builder.Property(q => q.Explanation)
               .HasMaxLength(2000);

        builder.Property(q => q.CreatedAt)
               .HasColumnType("datetime2")
               .IsRequired();

        builder.Property(q => q.UpdatedAt)
               .HasColumnType("datetime2")
               .IsRequired();

        builder.Property(q => q.IsDeleted)
               .HasDefaultValue(false);

        builder.HasIndex(q => q.IsDeleted);

        builder.HasQueryFilter(q => !q.IsDeleted);
    }
}
