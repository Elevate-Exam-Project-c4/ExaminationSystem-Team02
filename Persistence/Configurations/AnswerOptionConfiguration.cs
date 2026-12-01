using exam_system.Domain.Entities.Attempts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace exam_system.Persistence.Configurations;

internal class AnswerOptionConfiguration : IEntityTypeConfiguration<AnswerOption>
{
    public void Configure(EntityTypeBuilder<AnswerOption> builder)
    {
        builder.HasKey(a => a.Id);

        builder.Property(a => a.Text)
               .IsRequired()
               .HasMaxLength(1000);

        builder.Property(a => a.IsDeleted)
               .HasDefaultValue(false);

        builder.HasQueryFilter(a => !a.IsDeleted);
        builder.HasIndex(x => x.IsDeleted);
    }
}
