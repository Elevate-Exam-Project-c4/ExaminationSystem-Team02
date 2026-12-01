using exam_system.Domain.Entities.Options;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace exam_system.Persistence.Configurations;

internal class OptionConfiguration : IEntityTypeConfiguration<Option>
{
    public void Configure(EntityTypeBuilder<Option> builder)
    {
        builder.ToTable("Options");

        builder.HasKey(o => o.Id);

        builder.Property(o => o.Text)
               .IsRequired()
               .HasMaxLength(1000);

        builder.Property(o => o.IsDeleted)
               .HasDefaultValue(false);

        builder.HasQueryFilter(o => !o.IsDeleted);
    }
}
