using exam_system.Domain.Entities.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace exam_system.Persistence.Configurations;

public sealed class OtpCodesConfiguration : IEntityTypeConfiguration<OtpCode>
{
    public void Configure(EntityTypeBuilder<OtpCode> builder)
    {
        builder.ToTable("OtpCodes");

        builder.HasKey(o => o.Id);

        builder.Property(o => o.Email)
            .IsRequired()
            .HasMaxLength(320);

        builder.Property(o => o.CodeHash)
            .IsRequired();

        builder.Property(o => o.ExpiresAt)
            .IsRequired();

        builder.Property(o => o.IsUsed)
        .IsRequired()
        .HasDefaultValue(false);

        builder.Property(o => o.AttemptCount)
        .IsRequired()
        .HasDefaultValue(0);

        builder.Property(o => o.IsResend)
        .IsRequired()
        .HasDefaultValue(false);

        builder.Property(o => o.CreatedAt)
            .IsRequired();

        builder.Property(o => o.UpdatedAt);

        builder.Property(o => o.IsResend)
        .IsRequired()
        .HasDefaultValue(false);

        builder.Property(o => o.Purpose)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.HasIndex(o => new
        {
            o.Email,
            o.Purpose,
            o.CreatedAt,
            o.Id,
        }).IsDescending(false, false, true, false);

        
    }

}
